namespace KitRelay;
public sealed record Equipment(string Tag,string Name,string Category,string Location,int Total,int Service,int Reorder)
{
    public string? Note {get; init;}
}
public sealed record EquipmentStock(Equipment Item,long Out)
{
    public long Available => Item.Total - Item.Service - Out;
    public bool Low => Available <= Item.Reorder;
}
internal static class EquipmentRules
{
    public static Equipment Validate(Equipment item)
    {
        static string Field(string? value,int max)
        {
            var x=(value??"").Trim();
            if(x.Length>max||x.Any(char.IsControl))throw new InvalidDataException("Check field length and remove control characters.");
            return x;
        }
        var tag=Field(item.Tag,40).ToUpperInvariant();
        var name=Field(item.Name,80);
        if(tag.Length==0||name.Length==0||!tag.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_' or '.'))
            throw new InvalidDataException("Enter a name and a tag using letters A–Z, digits, dash, underscore or period.");
        if(item.Total is <1 or >9999||item.Service<0||item.Service>item.Total||item.Reorder<0||item.Reorder>item.Total)
            throw new InvalidDataException("Total must be 1–9999. Service and low-stock threshold must be between zero and total.");
        return item with {Tag=tag,Name=name,Category=Field(item.Category,40),Location=Field(item.Location,60),Note=Field(item.Note,300)};
    }
}
