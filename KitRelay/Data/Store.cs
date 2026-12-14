using Android.Database;
using Android.Database.Sqlite;
using System.Globalization;
using System.Text.Json;
namespace KitRelay;
internal sealed class Store
{
 private readonly object gate=new();
 private bool initialized;
 private static string Now()=>DateTime.UtcNow.ToString("O",CultureInfo.InvariantCulture);
 private static string Key(Guid id)=>id.ToString("D");
 private static string S(ICursor c,int column)=>c.GetString(column)??"";
 private Task<T> Run<T>(Func<SQLiteDatabase,T> work)=>Task.Run(()=>
 {
  lock(gate)
  {
   var dir=FileSystem.AppDataDirectory;Directory.CreateDirectory(dir);
   using var db=SQLiteDatabase.OpenOrCreateDatabase(Path.Combine(dir,"kitrelay-v2.db"),null)??throw new IOException("Cannot open local database.");
   try {if(!initialized){Init(db,dir);initialized=true;}return work(db);}
   finally{db.Close();}
  }
 });
 private static T Tx<T>(SQLiteDatabase db,Func<T> action)
 {
  db.BeginTransaction();try{var result=action();db.SetTransactionSuccessful();return result;}finally{db.EndTransaction();}
 }
 private static SQLiteStatement Bind(SQLiteDatabase db,string sql,object[] args)
 {
  var statement=db.CompileStatement(sql)??throw new IOException("Cannot prepare the database command.");
  try
  {
   for(int i=0;i<args.Length;i++)
    if(args[i] is string s)statement.BindString(i+1,s);else statement.BindLong(i+1,Convert.ToInt64(args[i],CultureInfo.InvariantCulture));
   return statement;
  }
  catch{statement.Close();statement.Dispose();throw;}
 }
 private static long Write(SQLiteDatabase db,string sql,bool insert,params object[] args)
 {
  using var statement=Bind(db,sql,args);
  try{return insert?statement.ExecuteInsert():statement.ExecuteUpdateDelete();}finally{statement.Close();}
 }
 private static long? Scalar(SQLiteDatabase db,string sql,params string[] args)
 {
  using var c=db.RawQuery(sql,args)??throw new IOException("Cannot query the local database.");return c.MoveToFirst()?c.GetLong(0):null;
 }
 private static bool Meta(SQLiteDatabase db,string key)=>Scalar(db,"SELECT 1 FROM meta WHERE key=?",key)!=null;
 private static void Mark(SQLiteDatabase db,string key)=>Write(db,"INSERT OR IGNORE INTO meta(key) VALUES(?)",true,key);
 private static bool Exists(SQLiteDatabase db,Guid id)=>Scalar(db,"SELECT 1 FROM loans WHERE id=?",Key(id))!=null;
 private static void Log(SQLiteDatabase db,Loan x,string what)=>Write(db,"INSERT INTO history(loan_id,item,action,at_utc) VALUES(?,?,?,?)",true,Key(x.Id),x.Item,what,Now());
 private static object[] Fields(Loan x)=>[x.Item,x.Borrower,x.DueDate.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),x.Returned,x.Tag,x.Category,x.Location,x.Notes,x.Quantity,x.Favorite,x.Archived,x.Changed];
 private static void Insert(SQLiteDatabase db,Loan x)=>Write(db,Sql.Add,true,[Key(x.Id),..Fields(x)]);
 private static void Init(SQLiteDatabase db,string dir)=>Tx(db,()=>
 {
  foreach(var sql in new[]{Sql.LoanTable,Sql.CatalogTable,Sql.HistoryTable,Sql.MetaTable,Sql.LoanIndex})db.ExecSQL(sql);
  if(!Meta(db,"v1-import-complete"))
  {
   var old=Path.Combine(dir,"kitrelay-loans.json");
   if(File.Exists(old))
   {
    using var stream=File.OpenRead(old);
    var data=JsonSerializer.Deserialize(stream,KitJson.Default.LoanList)??throw new InvalidDataException("The older JSON file is empty. It has not been changed.");
    foreach(var raw in data)
    {
     var x=Rules.Loan(raw??throw new InvalidDataException("An older record is invalid. The original file is unchanged."));
     if(!Exists(db,x.Id)&&!Meta(db,"deleted:"+Key(x.Id))){Insert(db,x);Log(db,x,"Migrated from v1");}
    }
   }
   Mark(db,"v1-import-complete");
  }
  return true;
 });
 private static List<Loan> Loans(SQLiteDatabase db,string sql=Sql.Read,string[]? args=null)
 {
  using var c=db.RawQuery(sql,args)??throw new IOException("Cannot read handoffs.");
  var rows=new List<Loan>();
  while(c.MoveToNext())rows.Add(new Loan(Guid.Parse(S(c,0)),S(c,1),S(c,2),DateTime.ParseExact(S(c,3),"yyyy-MM-dd",CultureInfo.InvariantCulture),c.GetInt(4)!=0)
  {Tag=S(c,5),Category=S(c,6),Location=S(c,7),Notes=S(c,8),Quantity=c.GetInt(9),Favorite=c.GetInt(10)!=0,Archived=c.GetInt(11)!=0,Changed=S(c,12)});
  return rows;
 }
 private static Loan? Get(SQLiteDatabase db,Guid id)=>Loans(db,"SELECT "+Sql.Columns+" FROM loans WHERE id=?",[Key(id)]).FirstOrDefault();
 private static List<Stock> Stocks(SQLiteDatabase db)
 {
  using var c=db.RawQuery(Sql.Catalog,null)??throw new IOException("Cannot read catalog.");var rows=new List<Stock>();
  while(c.MoveToNext())rows.Add(new(new Equipment(S(c,0),S(c,1),S(c,2),S(c,3),c.GetInt(4),c.GetInt(5),c.GetInt(6)){Note=S(c,7)},c.GetLong(8)));
  return rows;
 }
 public Task<List<Loan>> ReadAsync()=>Run(db=>Loans(db));
 public Task<Loan?> FindAsync(Guid id)=>Run(db=>Get(db,id));
 public Task<List<Stock>> InventoryAsync()=>Run(Stocks);
 public Task<Backup> SnapshotAsync()=>Run(db=>new Backup(3,Loans(db)){Catalog=Stocks(db).Select(x=>x.Item).ToList()});
 private static void EnsureStock(SQLiteDatabase db,Loan x,Loan? before=null)
 {
  if(x.Returned||x.Tag.Length==0)return;
  var cap=Scalar(db,Sql.Capacity,x.Tag);if(cap is null)return;
  var other=Scalar(db,Sql.Other,x.Tag,Key(x.Id))??0;
  var old=before is {Returned:false}&&string.Equals(before.Tag,x.Tag,StringComparison.OrdinalIgnoreCase)?before.Quantity:0;
  if(other+x.Quantity>cap.Value&&x.Quantity>old)throw new InvalidDataException($"{x.Tag} has only {Math.Max(0,cap.Value-other)} available for this handoff.");
 }
 public Task SaveAsync(Loan raw,string action,bool create=false)=>Run(db=>Tx(db,()=>
 {
  var x=Rules.Loan(raw) with{Changed=Now()};var before=Get(db,x.Id);
  if(create?(before is not null||Meta(db,"deleted:"+Key(x.Id))):before is null)throw new InvalidOperationException("That handoff is no longer available for this change.");
  if(!create&&before!.Changed!=raw.Changed)throw new InvalidOperationException("This handoff changed. Reopen it before editing.");
  EnsureStock(db,x,before);
  if(create)Insert(db,x);else Write(db,Sql.Update,false,[..Fields(x),Key(x.Id)]);
  Log(db,x,action);return true;
 }));
 public Task ReturnAsync(Guid id,int quantity,string expectedChanged)=>Run(db=>Tx(db,()=>
 {
  var before=Get(db,id)??throw new InvalidOperationException("Handoff was removed.");
  if(before.Changed!=expectedChanged)throw new InvalidOperationException("This handoff changed. Reopen it before recording a return.");
  if(before.Returned||quantity<1||quantity>before.Quantity)throw new InvalidDataException("Enter a quantity that is still checked out.");
  if(quantity==before.Quantity)
  {
   var complete=before with{Returned=true,Changed=Now()};Write(db,Sql.Update,false,[..Fields(complete),Key(id)]);Log(db,complete,"Returned all units");
  }
  else
  {
   var rest=before with{Quantity=before.Quantity-quantity,Changed=Now()};Write(db,Sql.Update,false,[..Fields(rest),Key(id)]);
   var receipt=before with{Id=Guid.NewGuid(),Quantity=quantity,Returned=true,Archived=false,Favorite=false,Changed=Now()};
   Insert(db,receipt);Log(db,receipt,"Created partial return receipt");Log(db,rest,$"Returned {quantity} of {before.Quantity} units");
  }
  return true;
 }));
 public Task DeleteAsync(Loan x)=>Run(db=>Tx(db,()=>
 {
  var latest=Get(db,x.Id);
  if(latest is not null&&latest.Changed!=x.Changed)throw new InvalidOperationException("This handoff changed. Reopen it before deleting.");
  if(Write(db,"DELETE FROM loans WHERE id=?",false,Key(x.Id))>0){Mark(db,"deleted:"+Key(x.Id));Log(db,x,"Deleted");}return true;
 }));
 private static object[] StockFields(Equipment e)=>[e.Name,e.Category,e.Location,e.Total,e.Service,e.Reorder,e.Note??""];
 private static void SaveStock(SQLiteDatabase db,Equipment e,bool create)
 {
  var outCount=Scalar(db,Sql.Out,e.Tag)??0;
  if(e.Total-e.Service<outCount)throw new InvalidDataException($"{e.Tag} already has {outCount} checked out. Increase usable stock or return units first.");
  if(create)
  {
   if(Scalar(db,Sql.Capacity,e.Tag)!=null)throw new InvalidDataException("That catalog tag already exists.");
   Write(db,Sql.StockAdd,true,[e.Tag,..StockFields(e)]);
  }
  else if(Write(db,Sql.StockUpdate,false,[..StockFields(e),e.Tag])!=1)throw new InvalidDataException("The catalog entry no longer exists.");
 }
 public Task SaveStockAsync(Equipment equipment,bool create)=>Run(db=>Tx(db,()=>{SaveStock(db,Rules.Equipment(equipment),create);return true;}));
 public Task RemoveStockAsync(string tag)=>Run(db=>Tx(db,()=>
 {
  if((Scalar(db,Sql.Out,tag)??0)>0)throw new InvalidDataException("Return the outstanding units before removing this catalog entry.");
  Write(db,"DELETE FROM equipment WHERE tag=?",false,tag);return true;
 }));
 public Task<(int Loans,int Catalog)> ImportAsync(Backup backup)=>Run(db=>Tx(db,()=>
 {
  int loans=0,catalog=0;
  foreach(var raw in backup.Catalog??[])
  {
   var e=Rules.Equipment(raw);if(Scalar(db,Sql.Capacity,e.Tag)!=null)continue;
   SaveStock(db,e,true);catalog++;
  }
  foreach(var raw in backup.Loans)
  {
   var x=Rules.Loan(raw);if(Exists(db,x.Id)||Meta(db,"deleted:"+Key(x.Id)))continue;
   EnsureStock(db,x);Insert(db,x);Log(db,x,"Imported");loans++;
  }
  return (loans,catalog);
 }));
 public Task<List<Audit>> HistoryAsync(Guid? id=null)=>Run(db=>
 {
  var sql="SELECT item,action,at_utc FROM history"+(id.HasValue?" WHERE loan_id=?":"")+" ORDER BY seq DESC LIMIT 200";
  using var c=db.RawQuery(sql,id.HasValue?new[]{Key(id.Value)}:null)??throw new IOException("Cannot read history.");
  var list=new List<Audit>();while(c.MoveToNext())list.Add(new(S(c,0),S(c,1),S(c,2)));return list;
 });
}
