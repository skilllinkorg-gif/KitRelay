using System.Globalization;
using System.Text;
using System.Text.Json;
namespace KitRelay;
internal static class Sharing
{
 private const int Limit=20*1024*1024;
 private static string NewFile(string name,string extension)
 {
  var dir=Path.Combine(FileSystem.CacheDirectory,"sharing-root");Directory.CreateDirectory(dir);
  return Path.Combine(dir,$"kitrelay-{name}-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.{extension}");
 }
 private static Task Send(string file,string mime)=>Share.Default.RequestAsync(new ShareFileRequest{Title="Share KitRelay file",File=new ShareFile(file,mime)});
 public static Task ShareReceiptAsync(Loan x)=>Share.Default.RequestAsync(new ShareTextRequest{Title="KitRelay handoff summary",Text=$"KitRelay handoff\nEquipment: {x.Item}\nBorrower: {x.Borrower}\nUnits: {x.Quantity}\nDue: {x.DueDate:dd MMM yyyy}\nStatus: {x.State}\nTag: {Ui.Present(x.Tag)}"});
 public static async Task ExportAsync(Backup backup)
 {
  if(backup.Loans.Count>10000||(backup.Catalog?.Count??0)>10000)throw new InvalidDataException("Use CSV for datasets larger than 10,000 entries per section.");
  var bytes=JsonSerializer.SerializeToUtf8Bytes(backup,KitJson.Default.BackupFile);
  if(bytes.Length>Limit)throw new InvalidDataException("This backup exceeds 20 MB. Use the CSV report options.");
  var file=NewFile("backup","json");await File.WriteAllBytesAsync(file,bytes);await Send(file,"application/json");
 }
 private static string Cell(string value)
 {
  var t=value.TrimStart();if((t.Length>0&&"=+-@".Contains(t[0]))||value.StartsWith('\t')||value.StartsWith('\r')||value.StartsWith('\n'))value="'"+value;
  return "\""+value.Replace("\"","\"\"")+"\"";
 }
 private static string N(long value)=>value.ToString(CultureInfo.InvariantCulture);
 private static async Task Csv(string name,string header,IEnumerable<string[]> rows)
 {
  var file=NewFile(name,"csv");
  await using(var writer=new StreamWriter(file,false,new UTF8Encoding(true)))
  {
   await writer.WriteLineAsync(header);
   foreach(var row in rows)await writer.WriteLineAsync(string.Join(",",row.Select(Cell)));
  }
  await Send(file,"text/csv");
 }
 public static Task LoansCsv(IEnumerable<Loan> rows)=>Csv("loans","Equipment,Borrower,Quantity,Due date,Status,Tag,Category,Location,Notes,Archived,Favorited",
  rows.Select(x=>new[]{x.Item,x.Borrower,N(x.Quantity),x.DueDate.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),x.State,x.Tag,x.Category,x.Location,x.Notes,x.Archived.ToString(),x.Favorite.ToString()}));
 public static Task StockCsv(IEnumerable<Stock> rows)=>Csv("stock","Tag,Equipment,Category,Location,Total,Service,Checked out,Available,Low threshold,Note",
  rows.Select(x=>new[]{x.Item.Tag,x.Item.Name,x.Item.Category,x.Item.Location,N(x.Item.Total),N(x.Item.Service),N(x.Out),N(x.Available),N(x.Item.Reorder),x.Item.Note??""}));
 public static async Task<Backup?> PickBackupAsync()
 {
  var picked=await FilePicker.Default.PickAsync(new PickOptions{PickerTitle="Choose KitRelay JSON backup"});if(picked is null)return null;
  await using var input=await picked.OpenReadAsync();using var data=new MemoryStream();var chunk=new byte[8192];
  for(int n;(n=await input.ReadAsync(chunk.AsMemory()))>0;){if(data.Length+n>Limit)throw new InvalidDataException("Backup exceeds 20 MB.");data.Write(chunk,0,n);}
  data.Position=0;using var doc=await JsonDocument.ParseAsync(data);
  var root=doc.RootElement;
  Backup? parsed=root.ValueKind==JsonValueKind.Array?new Backup(1,root.Deserialize(KitJson.Default.LoanList)??[]):root.Deserialize(KitJson.Default.BackupFile);
  if(parsed is null||parsed.Version is <1 or >3||parsed.Loans is null||parsed.Loans.Count>10000||(parsed.Catalog?.Count??0)>10000)throw new InvalidDataException("Use a KitRelay v1, v2 or v3 backup with up to 10,000 entries per section.");
  var loans=parsed.Loans.Select(x=>Rules.Loan(x??throw new InvalidDataException("A handoff entry is empty."))).ToList();
  var equipment=(parsed.Catalog??[]).Select(x=>Rules.Equipment(x??throw new InvalidDataException("A catalog entry is empty."))).ToList();
  if(loans.Select(x=>x.Id).Distinct().Count()!=loans.Count||equipment.Select(x=>x.Tag).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=equipment.Count)throw new InvalidDataException("This file contains duplicate IDs or tags.");
  return new Backup(3,loans){Catalog=equipment};
 }
}
