using Microsoft.AspNetCore.StaticFiles;

namespace webapi.Services;

public class DownloadManagementService
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public DownloadManagementService(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }



    public string DownloadFile(string FilePath)
    {
        string fileName = Path.GetFileName(FilePath);
        string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, FilePath);
        if (System.IO.File.Exists(fileFolder))
        {
            string? contentType = "";
            new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);

            return $"{fileFolder}@{contentType}";
        }

        return "";
    }
}
