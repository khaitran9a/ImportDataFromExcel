using System.Data;

namespace server.Services;

public interface IExcelService
{
    Task<string> UploadFile(IFormFile file);
    List<string> GetSheets(string filePath);
    DataTable GetPreview(string filePath, string sheetName, int topN = 10);
    DataTable ReadData(string filePath, string sheetName);
}
