namespace server.Models;

public class ImportRequest
{
    public DbConnectionInfo Connection { get; set; }
    public string TableName { get; set; }
    public string FilePath { get; set; }
    public string SheetName { get; set; }
    public Dictionary<string, string> Mapping { get; set; }
    public ImportOptions Options { get; set; }
}

public class ImportOptions
{
    public bool Upsert { get; set; }
    public bool ContinueOnError { get; set; }
    public bool DeleteFileAfter { get; set; }
}

public class ImportResult
{
    public int TotalRows { get; set; }
    public int Inserted { get; set; }
    public int Errors { get; set; }
    public List<string> ErrorLogs { get; set; } = new();
}
