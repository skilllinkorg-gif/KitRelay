using System.Globalization;
namespace KitRelay;
internal sealed class HistoryPage : ToolPage
{
    public HistoryPage(List<LogEntry> rows):base("Activity history")
    {
        Text("Most recent 200 actions",true);
        if(rows.Count==0)Text("No activity recorded yet.");
        foreach(var row in rows)
        {
            var date=DateTimeOffset.TryParse(row.AtUtc,CultureInfo.InvariantCulture,DateTimeStyles.None,out var d)?d.ToLocalTime().ToString("dd MMM yyyy, HH:mm",CultureInfo.CurrentCulture):row.AtUtc;
            Text($"{row.Action} · {row.Item}");Text(date);
        }
    }
}
