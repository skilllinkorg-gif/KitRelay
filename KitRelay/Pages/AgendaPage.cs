namespace KitRelay;
internal sealed class AgendaPage : ToolPage
{
    public AgendaPage(List<Loan> rows,int horizon,LoanStore store):base("Return agenda")
    {
        Text("Plan equipment returns",true);Text($"Today is {DateTime.Today:dddd, dd MMM}. Upcoming window: {horizon} days.");
        var now=DateTime.Today;
        var open=rows.Where(x=>!x.Returned&&!x.Archived).OrderBy(x=>x.DueDate).ThenBy(x=>x.Item).ToList();
        Group("Overdue",open.Where(x=>x.DueDate<now),store);
        Group("Due today",open.Where(x=>x.DueDate==now),store);
        Group("Coming up",open.Where(x=>x.DueDate>now&&x.DueDate<=now.AddDays(horizon)),store);
        Group("Later",open.Where(x=>x.DueDate>now.AddDays(horizon)),store);
        var hidden=rows.Count(x=>x.Archived&&!x.Returned);
        if(hidden>0)Text($"{hidden} archived outstanding handoff(s) are omitted here but still reserve catalog stock.");
    }
    private void Group(string title,IEnumerable<Loan> source,LoanStore store)
    {
        var rows=source.ToList();Text($"{title} · {rows.Count}",true);
        if(rows.Count==0)Text("Nothing in this section.");
        foreach(var x in rows.Take(25))Action($"{x.DueDate:dd MMM} · {x.Item} · {x.Borrower}",()=>Navigation.PushAsync(new LoanDetailPage(x,store)));
        if(rows.Count>25)Text("Showing the first 25. Use the dashboard filters for the full list.");
    }
}
