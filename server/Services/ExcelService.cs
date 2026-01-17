using System.Data;
using ExcelDataReader;

namespace server.Services;

public class ExcelService : IExcelService
{
    static ExcelService()
    {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
    }

    public async Task<string> UploadFile(IFormFile file)
    {
        var tempPath = Path.GetTempFileName() + Path.GetExtension(file.FileName);
        using (var stream = new FileStream(tempPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        return tempPath;
    }

    public List<string> GetSheets(string filePath)
    {
        using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var sheets = new List<string>();
        do {
            sheets.Add(reader.Name);
        } while (reader.NextResult());
        return sheets;
    }

    public DataTable GetPreview(string filePath, string sheetName, int topN = 10)
    {
         var table = ReadSheet(filePath, sheetName, topN);
         return table;
    }

    public DataTable ReadData(string filePath, string sheetName)
    {
        // Read all data
        return ReadSheet(filePath, sheetName, -1);
    }

    private DataTable ReadSheet(string filePath, string sheetName, int limit)
    {
        using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        
        // Find sheet
        bool found = false;
        do {
            if (reader.Name == sheetName) {
                found = true;
                break;
            }
        } while (reader.NextResult());

        if (!found) throw new Exception($"Sheet {sheetName} not found");

        var conf = new ExcelDataSetConfiguration()
        {
             ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
             {
                 UseHeaderRow = true
             }
        };

        // We can't easily limit rows with AsDataSet directly if we want to be efficient, but for now strict implementation:
        // Use reader loop for limit
        
        var result = new DataTable();
        // Read header
        reader.Read(); // Header row (assumed handled by config if using DataSet, but here we do manual or use helper)
        
        // Actually AsDataSet is easier.
        var dataSet = reader.AsDataSet(conf);
        var table = dataSet.Tables[0];
        
        if (limit > 0 && table.Rows.Count > limit)
        {
            // Create a subset table
            var newTable = table.Clone();
            for(int i=0; i<limit; i++)
            {
                newTable.ImportRow(table.Rows[i]);
            }
            return newTable;
        }
        return table;
    }
}
