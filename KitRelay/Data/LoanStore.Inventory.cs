using Android.Database.Sqlite;
namespace KitRelay;
public sealed partial class LoanStore
{
    private static long? Scalar(SQLiteDatabase db,string sql,params string[] args)
    {
        using var c=db.RawQuery(sql,args)??throw new IOException("Cannot read stock information.");
        return c.MoveToFirst()?c.GetLong(0):null;
    }
    private static object[] EquipmentValues(Equipment e)=>[e.Tag,e.Name,e.Category,e.Location,e.Total,e.Service,e.Reorder,e.Note??""];
    private static List<EquipmentStock> ReadStock(SQLiteDatabase db)
    {
        using var c=db.RawQuery(InventorySql.Stock,null)??throw new IOException("Cannot read equipment.");
        var items=new List<EquipmentStock>();
        while(c.MoveToNext())items.Add(new(new Equipment(Col(c,0),Col(c,1),Col(c,2),Col(c,3),c.GetInt(4),c.GetInt(5),c.GetInt(6)){Note=Col(c,7)},c.GetLong(8)));
        return items;
    }
    public Task<List<EquipmentStock>> InventoryAsync()=>Run(ReadStock);
    private static void EnsureEquipmentCapacity(SQLiteDatabase db,Equipment e)
    {
        var outCount=Scalar(db,InventorySql.Outstanding,e.Tag)??0;
        if(e.Total-e.Service<outCount)throw new InvalidDataException($"{e.Tag} already has {outCount} checked out. Total minus service units must cover them.");
    }
    public Task SaveEquipmentAsync(Equipment raw,bool create)=>Run(db=>Tx(db,()=>
    {
        var e=EquipmentRules.Validate(raw);EnsureEquipmentCapacity(db,e);
        if(create)
        {
            if(Execute(db,InventorySql.Insert,EquipmentValues(e))==-1)throw new InvalidDataException("That equipment tag is already in use.");
        }
        else if(Change(db,InventorySql.Update,e.Name,e.Category,e.Location,e.Total,e.Service,e.Reorder,e.Note??"",e.Tag)!=1)
            throw new InvalidDataException("That equipment entry no longer exists.");
        return true;
    }));
    public Task RemoveEquipmentAsync(Equipment e)=>Run(db=>Tx(db,()=>
    {
        if((Scalar(db,InventorySql.Outstanding,e.Tag)??0)>0)throw new InvalidDataException("Return the outstanding units before removing this catalog entry.");
        Change(db,InventorySql.Remove,e.Tag);return true;
    }));
    private static void EnsureStock(SQLiteDatabase db,Loan x)
    {
        if(x.Returned||x.Tag.Length==0)return;
        var capacity=Scalar(db,InventorySql.Capacity,x.Tag);
        if(capacity is null)return; // Existing custom tags remain supported.
        var other=Scalar(db,InventorySql.OtherLoans,x.Tag,x.Id.ToString())??0;
        var previous=Scalar(db,InventorySql.CurrentLoan,x.Id.ToString(),x.Tag)??0;
        if(other+x.Quantity>capacity.Value&&x.Quantity>previous)
            throw new InvalidDataException($"{x.Tag} has only {Math.Max(0,capacity.Value-other)} available for this handoff.");
    }
}
