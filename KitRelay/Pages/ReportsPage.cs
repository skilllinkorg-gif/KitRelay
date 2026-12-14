namespace KitRelay;
internal sealed class ReportsPage : ToolPage
{
    public ReportsPage(List<Loan> rows,int days):base("Reports")
    {
        var current=rows.Where(x=>!x.Archived).ToList();var open=current.Where(x=>!x.Returned).ToList();
        Text("Handoff summary",true);Text($"{rows.Count} total · {open.Count} active · {current.Count-open.Count} returned · {rows.Count-current.Count} archived");
        Text($"{open.Sum(x=>(long)x.Quantity)} units on loan · {open.Count(x=>x.State=="Overdue")} overdue · {open.Count(x=>LoanQuery.Soon(x,days))} due through the next {days} days");
        Text("Active units by category",true);
        if(open.Count==0)Text("No active loans.");
        foreach(var g in open.GroupBy(x=>x.Category.Length==0?"Uncategorized":x.Category,StringComparer.OrdinalIgnoreCase).OrderByDescending(g=>g.Sum(x=>(long)x.Quantity)))
            Text($"{g.Key}: {g.Sum(x=>(long)x.Quantity)} units across {g.Count()} handoffs");
        Text("Next 10 outstanding returns",true);foreach(var x in open.OrderBy(x=>x.DueDate).Take(10))Text($"{x.DueDate:dd MMM yyyy} · {x.Item} · {x.Borrower}");
    }
}
