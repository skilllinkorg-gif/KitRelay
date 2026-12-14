namespace KitRelay;
internal static class LoanRules
{
    public static Loan Normalize(Loan x)
    {
        static string Clean(string? s,int n)
        {
            var t=(s??"").Trim();
            if(t.Length>n || t.Contains('\0')) throw new InvalidDataException("A field is too long or contains an invalid character.");
            return t;
        }
        var item=Clean(x.Item,80); var borrower=Clean(x.Borrower,80);
        if(x.Id==Guid.Empty || item.Length==0 || borrower.Length==0) throw new InvalidDataException("Equipment name and borrower are required.");
        if(x.Quantity is <1 or >999 || x.DueDate.Year is <1900 or >2100) throw new InvalidDataException("Use quantity 1–999 and a date between 1900 and 2100.");
        return x with {Item=item,Borrower=borrower,DueDate=x.DueDate.Date,Tag=Clean(x.Tag,40),Category=Clean(x.Category,40),Location=Clean(x.Location,60),Notes=Clean(x.Notes,800),Changed=Clean(x.Changed,40)};
    }
}
