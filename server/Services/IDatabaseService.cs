using server.Models;

namespace server.Services;

public interface IDatabaseService
{
    Task<bool> TestConnection(DbConnectionInfo connection);
    Task<List<string>> GetTables(DbConnectionInfo connection);
    Task<List<ColumnInfo>> GetColumns(DbConnectionInfo connection, string tableName);
    Task<ImportResult> ImportData(ImportRequest request, System.Data.DataTable data);
}

public class ColumnInfo
{
    public string Name { get; set; }
    public string DataType { get; set; }
    public bool IsNullable { get; set; }
}
