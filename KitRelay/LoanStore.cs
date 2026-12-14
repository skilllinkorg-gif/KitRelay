using System.Text.Json;
using Microsoft.Maui.Storage;

namespace KitRelay;

public sealed class LoanStore
{
    private string DataPath => Path.Combine(FileSystem.AppDataDirectory, "kitrelay-loans.json");

    public async Task<List<Loan>> ReadAsync()
    {
        try
        {
            await using var stream = File.OpenRead(DataPath);
            return await JsonSerializer.DeserializeAsync(stream, LoanJsonContext.Default.ListLoan)
                ?? throw new JsonException("The records file contains no list.");
        }
        catch (FileNotFoundException) { return []; }
    }

    public async Task SaveAsync(List<Loan> loans)
    {
        Directory.CreateDirectory(FileSystem.AppDataDirectory);
        var temp = DataPath + ".tmp";
        try
        {
            await using (var stream = File.Create(temp))
                await JsonSerializer.SerializeAsync(stream, loans, LoanJsonContext.Default.ListLoan);
            File.Move(temp, DataPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    public async Task<string> CreateExportAsync(List<Loan> loans)
    {
        var name = $"kitrelay-export-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.json";
        var path = Path.Combine(FileSystem.CacheDirectory, name);
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, loans, LoanJsonContext.Default.ListLoan);
        return path;
    }
}
