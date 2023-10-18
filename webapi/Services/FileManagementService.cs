using webapi.DTOs;


namespace webapi.Services;

public class FileManagementService
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public FileManagementService(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public List<UploadFilesDTO> UploadFile(FormFilesDTO formFile)
    {
        List<UploadFilesDTO> fileList = new List<UploadFilesDTO>();

        string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, formFile.filePath);
        if (!Directory.Exists(fileFolder))
        {
            Directory.CreateDirectory(fileFolder);
        }

        try
        {
            for (int i = 0; i < formFile.files.Count; i++)
            {
                string fileName = formFile.files[i].FileName;
                string absolutePath = Path.Combine(fileFolder, formFile.files[i].FileName);

                if (System.IO.File.Exists(absolutePath))
                {
                    throw new Exception("檔案名稱重複，請再次確認 !");
                }

                using (FileStream stream = new FileStream(absolutePath, FileMode.Create))
                {
                    formFile.files[i].CopyTo(stream);
                }

                fileList.Add(new UploadFilesDTO()
                {
                    FileName = fileName,
                    FilePath = formFile.filePath + "\\" + fileName,
                    UploadDate = DateTime.Now,
                });
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return fileList;
    }

}
