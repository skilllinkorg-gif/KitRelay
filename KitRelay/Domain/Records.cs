using System.Text.Json.Serialization;
namespace KitRelay;
public sealed record Loan(Guid Id,string Item,string Borrower,DateTime DueDate,bool Returned)
{
 public string Tag {get; init;}="";
 public string Category {get; init;}="";
 public string Location {get; init;}="";
 public string Notes {get; init;}="";
 public int Quantity {get; init;}=1;
 public bool Favorite {get; init;}
 public bool Archived {get; init;}
 public string Changed {get; init;}="";
 [JsonIgnore] public string State=>Archived?"Archived":Returned?"Returned":DueDate.Date<DateTime.Today?"Overdue":DueDate.Date==DateTime.Today?"Due today":"On loan";
}
public sealed record Equipment(string Tag,string Name,string Category,string Location,int Total,int Service,int Reorder)
{
 public string? Note {get;init;}
}
public sealed record Stock(Equipment Item,long Out)
{
 public long Available=>Item.Total-Item.Service-Out;
 public bool Low=>Available<=Item.Reorder;
}
public sealed record Audit(string Item,string Action,string Utc);
public sealed record Backup(int Version,List<Loan> Loans)
{
 public List<Equipment>? Catalog {get;init;}
}
[JsonSerializable(typeof(Backup),TypeInfoPropertyName="BackupFile")]
[JsonSerializable(typeof(List<Loan>),TypeInfoPropertyName="LoanList")]
internal partial class KitJson : JsonSerializerContext { }
internal static class Rules
{
 public static string Text(string? value,int max)
 {
  var text=(value??"").Trim();
  if(text.Length>max||text.Contains('\0'))throw new InvalidDataException($"Keep this field to {max} characters.");
  return text;
 }
 public static Loan Loan(Loan x)
 {
  var item=Text(x.Item,80);var borrower=Text(x.Borrower,80);
  if(x.Id==Guid.Empty||item.Length==0||borrower.Length==0)throw new InvalidDataException("Equipment and borrower are required.");
  if(x.Quantity is <1 or >999||x.DueDate.Year is <1900 or >2100)throw new InvalidDataException("Use 1–999 units and a date from 1900 to 2100.");
  return x with {Item=item,Borrower=borrower,DueDate=x.DueDate.Date,Tag=Text(x.Tag,40),Category=Text(x.Category,40),Location=Text(x.Location,60),Notes=Text(x.Notes,800),Changed=Text(x.Changed,40)};
 }
 public static Equipment Equipment(Equipment x)
 {
  var tag=Text(x.Tag,40).ToUpperInvariant();var name=Text(x.Name,80);
  if(name.Length==0||tag.Length==0||!tag.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_' or '.'))throw new InvalidDataException("Enter a name and a tag using letters, digits, dash, period or underscore.");
  if(x.Total is <1 or >9999||x.Service<0||x.Service>x.Total||x.Reorder<0||x.Reorder>x.Total)throw new InvalidDataException("Total: 1–9999. In service and threshold: between 0 and total.");
  return x with{Tag=tag,Name=name,Category=Text(x.Category,40),Location=Text(x.Location,60),Note=Text(x.Note,300)};
 }
}
