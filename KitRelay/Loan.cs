using System.Text.Json.Serialization;

namespace KitRelay;

public sealed record Loan(Guid Id, string Item, string Borrower, DateTime DueDate, bool Returned)
{
    [JsonIgnore] public string Detail => $"{Borrower}  |  Due {DueDate:dd MMM yyyy}";
    [JsonIgnore] public string Status => Returned ? "RETURNED" :
        DueDate.Date < DateTime.Today ? "OVERDUE" : "ON LOAN";
}

[JsonSerializable(typeof(List<Loan>))]
internal partial class LoanJsonContext : JsonSerializerContext { }
