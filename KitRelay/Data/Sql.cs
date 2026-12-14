namespace KitRelay;
internal static class Sql
{
 public const string LoanTable="CREATE TABLE IF NOT EXISTS loans(id TEXT PRIMARY KEY NOT NULL,item TEXT NOT NULL,borrower TEXT NOT NULL,due TEXT NOT NULL,returned INTEGER NOT NULL,tag TEXT NOT NULL,category TEXT NOT NULL,location TEXT NOT NULL,notes TEXT NOT NULL,quantity INTEGER NOT NULL CHECK(quantity BETWEEN 1 AND 999),favorite INTEGER NOT NULL,archived INTEGER NOT NULL,changed TEXT NOT NULL)";
 public const string CatalogTable="CREATE TABLE IF NOT EXISTS equipment(tag TEXT PRIMARY KEY COLLATE NOCASE NOT NULL,name TEXT NOT NULL,category TEXT NOT NULL,location TEXT NOT NULL,total INTEGER NOT NULL CHECK(total BETWEEN 1 AND 9999),service INTEGER NOT NULL CHECK(service BETWEEN 0 AND total),threshold INTEGER NOT NULL CHECK(threshold BETWEEN 0 AND total),note TEXT NOT NULL)";
 public const string HistoryTable="CREATE TABLE IF NOT EXISTS history(seq INTEGER PRIMARY KEY,loan_id TEXT NOT NULL,item TEXT NOT NULL,action TEXT NOT NULL,at_utc TEXT NOT NULL)";
 public const string MetaTable="CREATE TABLE IF NOT EXISTS meta(key TEXT PRIMARY KEY NOT NULL)";
 public const string LoanIndex="CREATE INDEX IF NOT EXISTS loan_tag_open ON loans(tag COLLATE NOCASE,returned)";
 public const string Columns="id,item,borrower,due,returned,tag,category,location,notes,quantity,favorite,archived,changed";
 public const string Read="SELECT "+Columns+" FROM loans ORDER BY due,item COLLATE NOCASE";
 public const string Add="INSERT INTO loans("+Columns+") VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?)";
 public const string Update="UPDATE loans SET item=?,borrower=?,due=?,returned=?,tag=?,category=?,location=?,notes=?,quantity=?,favorite=?,archived=?,changed=? WHERE id=?";
 public const string Catalog="SELECT e.tag,e.name,e.category,e.location,e.total,e.service,e.threshold,e.note,COALESCE((SELECT SUM(l.quantity) FROM loans l WHERE l.tag COLLATE NOCASE=e.tag AND l.returned=0),0) FROM equipment e ORDER BY e.name COLLATE NOCASE,e.tag";
 public const string Out="SELECT COALESCE(SUM(quantity),0) FROM loans WHERE tag COLLATE NOCASE=? AND returned=0";
 public const string Other="SELECT COALESCE(SUM(quantity),0) FROM loans WHERE tag COLLATE NOCASE=? AND returned=0 AND id<>?";
 public const string Capacity="SELECT total-service FROM equipment WHERE tag=?";
 public const string StockAdd="INSERT INTO equipment(tag,name,category,location,total,service,threshold,note) VALUES(?,?,?,?,?,?,?,?)";
 public const string StockUpdate="UPDATE equipment SET name=?,category=?,location=?,total=?,service=?,threshold=?,note=? WHERE tag=?";
}
