namespace KitRelay;
internal sealed class TransferPage : ToolPage
{
    public TransferPage(LoanStore store):base("Backup and export")
    {
        Text("Keep a copy outside KitRelay",true);
        Text("Exports contain borrower names and notes. Save them only to a trusted destination. JSON includes the equipment catalog and all current and archived handoffs, but not preferences, deletion markers, or activity history.");
        Action("Share JSON backup",async()=>await TransferFiles.ExportAsync(await store.ReadAsync(),false,(await store.InventoryAsync()).Select(x=>x.Item).ToList()));
        Action("Share CSV report",async()=>await TransferFiles.ExportAsync(await store.ReadAsync(),true));
        Text("Import merges missing handoff IDs and catalog tags only. Existing and locally deleted handoffs are skipped. Incompatible stock cancels the entire merge. Older KitRelay JSON exports are accepted.");
        Action("Import JSON backup",async()=>
        {
            var file=await FilePicker.Default.PickAsync(new PickOptions{PickerTitle="Choose KitRelay JSON"});if(file is null)return;
            var backup=await TransferFiles.ReadAsync(file);
            var catalog=backup.Catalog??[];
            if(!await DisplayAlertAsync("Import handoffs?",$"Validated {backup.Loans.Count} handoffs and {catalog.Count} catalog entries. Existing records will not be overwritten.","Import","Cancel"))return;
            var result=await store.ImportWorkspaceAsync(backup.Loans,catalog);
            await DisplayAlertAsync("Import complete",$"{result.Loans} handoffs added, {backup.Loans.Count-result.Loans} skipped. {result.Equipment} catalog entries added, {catalog.Count-result.Equipment} skipped.","OK");
        });
    }
}
