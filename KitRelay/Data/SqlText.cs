namespace KitRelay;
internal static class SqlText
{
    public const string Loans="CREATE TABLE IF NOT EXISTS loans(id TEXT PRIMARY KEY NOT NULL,item TEXT NOT NULL,borrower TEXT NOT NULL,due TEXT NOT NULL,returned INTEGER NOT NULL,tag TEXT NOT NULL,category TEXT NOT NULL,location TEXT NOT NULL,notes TEXT NOT NULL,quantity INTEGER NOT NULL CHECK(quantity BETWEEN 1 AND 999),favorite INTEGER NOT NULL,archived INTEGER NOT NULL,changed TEXT NOT NULL)";
    public const string History="CREATE TABLE IF NOT EXISTS history(seq INTEGER PRIMARY KEY,loan_id TEXT NOT NULL,item TEXT NOT NULL,action TEXT NOT NULL,at_utc TEXT NOT NULL)";
    public const string Meta="CREATE TABLE IF NOT EXISTS meta(key TEXT PRIMARY KEY NOT NULL)";
    public const string Index="CREATE INDEX IF NOT EXISTS state_due ON loans(archived,returned,due)";
    public const string Read="SELECT id,item,borrower,due,returned,tag,category,location,notes,quantity,favorite,archived,changed FROM loans ORDER BY due";
    public const string Insert="INSERT OR IGNORE INTO loans VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?)";
    public const string Update="UPDATE loans SET item=?,borrower=?,due=?,returned=?,tag=?,category=?,location=?,notes=?,quantity=?,favorite=?,archived=?,changed=? WHERE id=?";
    public const string Delete="DELETE FROM loans WHERE id=?";
    public const string Mark="INSERT OR IGNORE INTO meta(key) VALUES(?)";
    public const string Has="SELECT key FROM meta WHERE key=?";
    public const string AddLog="INSERT INTO history(loan_id,item,action,at_utc) VALUES(?,?,?,?)";
}
