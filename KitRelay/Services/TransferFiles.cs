using System.Text;
using System.Text.Json;
using System.Globalization;
namespace KitRelay;
internal static class TransferFiles
{
    private const int MaxBytes=20*1024*1024;
    private static string Target(string ext)
    {
        var dir=Path.Combine(FileSystem.CacheDirectory,"sharing-root");Directory.CreateDirectory(dir);
        return Path.Combine(dir,$"kitrelay-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.{ext}");
    }
    public static async Task ExportAsync(List<Loan> rows,bool csv,List<Equipment>? catalog=null)
    {
        var path=Target(csv?"csv":"json");
        if(csv)
        {
            await using var w=new StreamWriter(path,false,new UTF8Encoding(true));
            await w.WriteLineAsync("Equipment,Borrower,Quantity,Due date,Status,Asset tag,Category,Location,Notes,Favorite,Archived");
            foreach(var x in rows) await w.WriteLineAsync(string.Join(",",new[]{x.Item,x.Borrower,x.Quantity.ToString(CultureInfo.InvariantCulture),x.DueDate.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),x.State,x.Tag,x.Category,x.Location,x.Notes,x.Favorite.ToString(),x.Archived.ToString()}.Select(Cell)));
        }
        else
        {
            if(rows.Count>10000) throw new InvalidDataException("JSON backups support up to 10,000 records.");
            var data=JsonSerializer.SerializeToUtf8Bytes(new Backup(3,rows){Catalog=catalog},LoanJsonContext.Default.BackupFile);
            if(data.Length>MaxBytes) throw new InvalidDataException("The JSON backup is too large (20 MB limit). Try a CSV report.");
            await File.WriteAllBytesAsync(path,data);
        }
        await Share.Default.RequestAsync(new ShareFileRequest{Title="Share KitRelay file",File=new ShareFile(path,csv?"text/csv":"application/json")});
    }
    private static string Cell(string value)
    {
        var t=value.TrimStart();
        if((t.Length>0&&"=+-@".Contains(t[0]))||value.StartsWith('\t')||value.StartsWith('\r')||value.StartsWith('\n'))value="'"+value;
        return "\""+value.Replace("\"","\"\"")+"\"";
    }
    public static async Task<Backup> ReadAsync(FileResult file)
    {
        await using var stream=await file.OpenReadAsync();using var memory=new MemoryStream();var chunk=new byte[8192];
        for(int n;(n=await stream.ReadAsync(chunk.AsMemory()))!=0;)
        {
            if(memory.Length+n>MaxBytes)throw new InvalidDataException("Choose a JSON backup no larger than 20 MB.");
            memory.Write(chunk,0,n);
        }
        memory.Position=0;using var doc=await JsonDocument.ParseAsync(memory);
        List<Loan>? rows;
        List<Equipment> catalog=[];
        if(doc.RootElement.ValueKind==JsonValueKind.Array)rows=doc.RootElement.Deserialize(LoanJsonContext.Default.LoanList);
        else
        {
            var backup=doc.RootElement.Deserialize(LoanJsonContext.Default.BackupFile);
            if(backup is null||backup.Version is not (2 or 3))throw new InvalidDataException("This is not a supported KitRelay backup.");
            rows=backup.Loans;
            if(backup.Version==3&&backup.Catalog is not null)catalog=backup.Catalog;
        }
        if(rows is null||rows.Count>10000)throw new InvalidDataException("A backup must contain a loan list of up to 10,000 records.");
        if(catalog.Count>10000)throw new InvalidDataException("The catalog may contain up to 10,000 entries.");
        var equipment=catalog.Select(x=>EquipmentRules.Validate(x??throw new InvalidDataException("Empty equipment entry."))).ToList();
        if(equipment.Select(x=>x.Tag).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=equipment.Count)throw new InvalidDataException("The backup has duplicate catalog tags.");
        return new Backup(3,rows.Select(x=>LoanRules.Normalize(x??throw new InvalidDataException("Empty record in backup."))).ToList()){Catalog=equipment};
    }
}
