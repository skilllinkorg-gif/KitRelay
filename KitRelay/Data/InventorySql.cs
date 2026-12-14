namespace KitRelay;
internal static class InventorySql
{
    public const string Table = "CREATE TABLE IF NOT EXISTS equipment(tag TEXT PRIMARY KEY COLLATE NOCASE NOT NULL,name TEXT NOT NULL,category TEXT NOT NULL,location TEXT NOT NULL,total INTEGER NOT NULL CHECK(total BETWEEN 1 AND 9999),service INTEGER NOT NULL CHECK(service BETWEEN 0 AND total),threshold INTEGER NOT NULL CHECK(threshold BETWEEN 0 AND total),note TEXT NOT NULL)";
    public const string TagIndex = "CREATE INDEX IF NOT EXISTS loan_tag_open ON loans(tag COLLATE NOCASE,returned)";
    public const string Stock = "SELECT e.tag,e.name,e.category,e.location,e.total,e.service,e.threshold,e.note,COALESCE((SELECT SUM(l.quantity) FROM loans l WHERE l.tag COLLATE NOCASE=e.tag AND l.returned=0),0) FROM equipment e ORDER BY e.name COLLATE NOCASE,e.tag";
    public const string Outstanding = "SELECT COALESCE(SUM(quantity),0) FROM loans WHERE tag COLLATE NOCASE=? AND returned=0";
    public const string Insert = "INSERT OR IGNORE INTO equipment(tag,name,category,location,total,service,threshold,note) VALUES(?,?,?,?,?,?,?,?)";
    public const string Update = "UPDATE equipment SET name=?,category=?,location=?,total=?,service=?,threshold=?,note=? WHERE tag=?";
    public const string Remove = "DELETE FROM equipment WHERE tag=?";
    public const string Capacity = "SELECT total-service FROM equipment WHERE tag=?";
    public const string OtherLoans = "SELECT COALESCE(SUM(quantity),0) FROM loans WHERE tag COLLATE NOCASE=? AND id<>? AND returned=0";
    public const string CurrentLoan = "SELECT quantity FROM loans WHERE id=? AND tag COLLATE NOCASE=? AND returned=0";
}
