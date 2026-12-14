using System.Text.Json.Serialization;
namespace KitRelay;
public sealed record Loan(Guid Id,string Item,string Borrower,DateTime DueDate,bool Returned)
{
    public string Tag { get; init; } = "";
    public string Category { get; init; } = "";
    public string Location { get; init; } = "";
    public string Notes { get; init; } = "";
    public int Quantity { get; init; } = 1;
    public bool Favorite { get; init; }
    public bool Archived { get; init; }
    public string Changed { get; init; } = "";
    [JsonIgnore] public string Title => Favorite ? "★ " + Item : Item;
    [JsonIgnore] public string State => Archived ? "Archived" : Returned ? "Returned" : DueDate.Date < DateTime.Today ? "Overdue" : DueDate.Date == DateTime.Today ? "Due today" : "On loan";
    [JsonIgnore] public string Subtitle => $"{State} · {Borrower} · {Quantity} unit(s) · {DueDate:dd MMM yyyy}";
}
public sealed record Backup(int Version,List<Loan> Loans)
{
    public List<Equipment>? Catalog {get; init;}
}
public sealed record LogEntry(string Item,string Action,string AtUtc);
[JsonSerializable(typeof(Loan),TypeInfoPropertyName="SingleLoan")]
[JsonSerializable(typeof(List<Loan>),TypeInfoPropertyName="LoanList")]
[JsonSerializable(typeof(Backup),TypeInfoPropertyName="BackupFile")]
internal partial class LoanJsonContext : JsonSerializerContext { }
