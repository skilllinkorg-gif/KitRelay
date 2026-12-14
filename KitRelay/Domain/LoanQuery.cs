namespace KitRelay;
internal static class LoanQuery
{
    public static bool Soon(Loan x,int days)=>!x.Archived&&!x.Returned&&x.DueDate>=DateTime.Today&&x.DueDate<=DateTime.Today.AddDays(days);
    public static List<Loan> Filter(List<Loan> all,int state,int sort,string? text,string? category,int days)
    {
        var query=all.Where(x=>state switch {1=>!x.Archived&&!x.Returned,2=>x.State=="Overdue",3=>Soon(x,days),4=>!x.Archived&&x.Returned,5=>!x.Archived&&x.Favorite,6=>x.Archived,_=>!x.Archived});
        if(category is not null) query=query.Where(x=>string.Equals(x.Category,category,StringComparison.OrdinalIgnoreCase));
        foreach(var word in (text??"").Split(' ',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
            query=query.Where(x=>new[]{x.Item,x.Borrower,x.Tag,x.Category,x.Location,x.Notes}.Any(v=>v.Contains(word,StringComparison.OrdinalIgnoreCase)));
        return (sort switch {1=>query.OrderByDescending(x=>x.Changed,StringComparer.Ordinal),2=>query.OrderBy(x=>x.Item,StringComparer.CurrentCultureIgnoreCase),3=>query.OrderBy(x=>x.Borrower,StringComparer.CurrentCultureIgnoreCase),_=>query.OrderBy(x=>x.DueDate)}).ThenBy(x=>x.Id).ToList();
    }
}
