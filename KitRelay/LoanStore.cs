using Android.Database;
using Android.Database.Sqlite;
using System.Globalization;
using System.Text.Json;
namespace KitRelay;
public sealed partial class LoanStore
{
    private readonly object gate=new();
    private bool initialized;
    private static string Now()=>DateTime.UtcNow.ToString("O",CultureInfo.InvariantCulture);
    private static string Col(ICursor c,int i)=>c.GetString(i)??"";
    private Task<T> Run<T>(Func<SQLiteDatabase,T> work)=>Task.Run(()=>
    {
        lock(gate)
        {
            var dir=FileSystem.AppDataDirectory; Directory.CreateDirectory(dir);
            using var db=SQLiteDatabase.OpenOrCreateDatabase(Path.Combine(dir,"kitrelay-v2.db"),null)??throw new IOException("Cannot open local database.");
            try { if(!initialized){Init(db,dir); initialized=true;} return work(db); }
            finally {db.Close();}
        }
    });
    private static T Tx<T>(SQLiteDatabase db,Func<T> action)
    {
        db.BeginTransaction();
        try {var result=action(); db.SetTransactionSuccessful(); return result;}
        finally {db.EndTransaction();}
    }
    private static SQLiteStatement Bind(SQLiteDatabase db,string sql,params object[] args)
    {
        var s=db.CompileStatement(sql)??throw new IOException("Cannot prepare SQL command.");
        try
        {
            for(int i=0;i<args.Length;i++)
                if(args[i] is string text) s.BindString(i+1,text);
                else s.BindLong(i+1,Convert.ToInt64(args[i],CultureInfo.InvariantCulture));
            return s;
        }
        catch {s.Close();s.Dispose();throw;}
    }
    private static long Execute(SQLiteDatabase db,string sql,params object[] args)
    {
        using var s=Bind(db,sql,args);
        try {return s.ExecuteInsert();} finally{s.Close();}
    }
    private static int Change(SQLiteDatabase db,string sql,params object[] args)
    {
        using var s=Bind(db,sql,args);
        try {return s.ExecuteUpdateDelete();} finally{s.Close();}
    }
    private static bool Has(SQLiteDatabase db,string key)
    {
        using var c=db.RawQuery(SqlText.Has,new[]{key})??throw new IOException("Cannot read database metadata.");
        return c.MoveToFirst();
    }
    private static object[] Fields(Loan x)=>[x.Item,x.Borrower,x.DueDate.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),x.Returned,x.Tag,x.Category,x.Location,x.Notes,x.Quantity,x.Favorite,x.Archived,x.Changed];
    private static bool Insert(SQLiteDatabase db,Loan x)=>Execute(db,SqlText.Insert,[x.Id.ToString(),..Fields(x)])!=-1;
    private static void Log(SQLiteDatabase db,Loan x,string action)=>Execute(db,SqlText.AddLog,x.Id.ToString(),x.Item,action,Now());
    private static void Init(SQLiteDatabase db,string dir)=>Tx(db,()=>
    {
        db.ExecSQL(SqlText.Loans);db.ExecSQL(SqlText.History);db.ExecSQL(SqlText.Meta);db.ExecSQL(SqlText.Index);
        db.ExecSQL(InventorySql.Table);db.ExecSQL(InventorySql.TagIndex);
        if(Has(db,"v1-import-complete")) return true;
        var original=Path.Combine(dir,"kitrelay-loans.json");
        if(File.Exists(original))
        {
            try
            {
                using var stream=File.OpenRead(original);
                var rows=JsonSerializer.Deserialize(stream,LoanJsonContext.Default.LoanList)??throw new InvalidDataException("Missing loan list.");
                foreach(var row in rows)
                {
                    var x=LoanRules.Normalize(row??throw new InvalidDataException("Empty record."));
                    if(Insert(db,x)) Log(db,x,"Migrated from v1");
                }
            }
            catch(Exception e) when(e is JsonException or InvalidDataException)
            {throw new InvalidDataException("Could not migrate v1 records. The original JSON was not changed. "+e.Message,e);}
        }
        Execute(db,SqlText.Mark,"v1-import-complete"); return true;
    });
    public Task<List<Loan>> ReadAsync()=>Run(db=>
    {
        using var c=db.RawQuery(SqlText.Read,null)??throw new IOException("Cannot read loan records.");
        var rows=new List<Loan>();
        while(c.MoveToNext()) rows.Add(new Loan(Guid.Parse(Col(c,0)),Col(c,1),Col(c,2),DateTime.ParseExact(Col(c,3),"yyyy-MM-dd",CultureInfo.InvariantCulture),c.GetInt(4)!=0)
        {Tag=Col(c,5),Category=Col(c,6),Location=Col(c,7),Notes=Col(c,8),Quantity=c.GetInt(9),Favorite=c.GetInt(10)!=0,Archived=c.GetInt(11)!=0,Changed=Col(c,12)});
        return rows;
    });
    public Task SaveAsync(Loan row,string action)=>Run(db=>Tx(db,()=>
    {
        var x=LoanRules.Normalize(row) with {Changed=Now()};
        if(Has(db,"deleted:"+x.Id)) throw new InvalidOperationException("That record was deleted.");
        EnsureStock(db,x);
        if(Change(db,SqlText.Update,[..Fields(x),x.Id.ToString()])==0 && !Insert(db,x)) throw new IOException("Record could not be saved.");
        Log(db,x,action); return true;
    }));
    public Task DeleteAsync(Loan x)=>Run(db=>Tx(db,()=>
    {
        if(Change(db,SqlText.Delete,x.Id.ToString())>0) Log(db,x,"Deleted");
        Execute(db,SqlText.Mark,"deleted:"+x.Id);return true;
    }));
    public Task<(int Loans,int Equipment)> ImportWorkspaceAsync(List<Loan> rows,List<Equipment> equipment)=>Run(db=>Tx(db,()=>
    {
        var count=0;var items=0;
        foreach(var entry in equipment)
        {
            var item=EquipmentRules.Validate(entry);
            if(Scalar(db,InventorySql.Capacity,item.Tag) is not null)continue;
            EnsureEquipmentCapacity(db,item);
            if(Execute(db,InventorySql.Insert,EquipmentValues(item))!=-1)items++;
        }
        foreach(var row in rows)
        {
            var x=LoanRules.Normalize(row);
            if(Has(db,"deleted:"+x.Id)||Scalar(db,"SELECT 1 FROM loans WHERE id=?",x.Id.ToString()) is not null)continue;
            EnsureStock(db,x);
            if(Insert(db,x)){Log(db,x,"Imported");count++;}
        }
        return (count,items);
    }));
    public Task<List<LogEntry>> LogAsync(Guid? id=null)=>Run(db=>
    {
        using var c=db.RawQuery(id.HasValue?"SELECT item,action,at_utc FROM history WHERE loan_id=? ORDER BY seq DESC LIMIT 200":"SELECT item,action,at_utc FROM history ORDER BY seq DESC LIMIT 200",id.HasValue?new[]{id.Value.ToString()}:null)??throw new IOException("Cannot read activity history.");
        var rows=new List<LogEntry>();while(c.MoveToNext()) rows.Add(new(Col(c,0),Col(c,1),Col(c,2)));return rows;
    });
}
