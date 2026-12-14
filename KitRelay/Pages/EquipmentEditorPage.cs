using System.Globalization;
namespace KitRelay;
internal sealed class EquipmentEditorPage : ToolPage
{
    public EquipmentEditorPage(LoanStore store,Equipment? item):base(item is null?"Add equipment":"Edit equipment")
    {
        Text(item is null?"Register a stock item":"Update stock details",true);
        Text("The tag links catalog stock to handoff records. An existing tag cannot be changed here.");
        var tag=Field("Asset tag (required)",item?.Tag,40);tag.IsReadOnly=item is not null;
        var name=Field("Equipment name (required)",item?.Name,80);
        var cat=Field("Category",item?.Category,40);var location=Field("Location",item?.Location,60);
        var total=Field("Total units",Num(item?.Total??1),4,true);
        var service=Field("Units unavailable for service",Num(item?.Service??0),4,true);
        var threshold=Field("Low-stock threshold",Num(item?.Reorder??1),4,true);
        var note=Field("Condition or storage note",item?.Note,300);
        Action("Save equipment",async()=>
        {
            var updated=new Equipment(tag.Text??"",name.Text??"",cat.Text??"",location.Text??"",Parse(total),Parse(service),Parse(threshold)){Note=note.Text};
            await store.SaveEquipmentAsync(updated,item is null);
            if(Navigation.NavigationStack.LastOrDefault()==this)await Navigation.PopAsync();
        });
    }
    private Entry Field(string label,string? value,int max,bool numeric=false)
    {
        Text(label);var e=new Entry{Text=value,MaxLength=max,Keyboard=numeric?Keyboard.Numeric:Keyboard.Default};
        SemanticProperties.SetDescription(e,label);Body.Children.Add(e);return e;
    }
    private static string Num(int n)=>n.ToString(CultureInfo.InvariantCulture);
    private static int Parse(Entry e)=>int.TryParse(e.Text,NumberStyles.None,CultureInfo.InvariantCulture,out var n)?n:throw new InvalidDataException("Enter a whole number in every stock field.");
}
