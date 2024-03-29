using webapi.DTOs;
using webapi.Interface.Repository;

namespace webapi.Services;

public class FileManagementService
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ICertificateRepository _certificateRepository;


    public FileManagementService(IWebHostEnvironment webHostEnvironment, ICertificateRepository certificateRepository)
    {
        _webHostEnvironment = webHostEnvironment;
        _certificateRepository = certificateRepository;
    }

    public List<UploadFilesDTO> UploadFile(string filePath, FormFilesDTO formFile)
    {
        List<UploadFilesDTO> fileList = new List<UploadFilesDTO>();

        string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, filePath);
        if (!Directory.Exists(fileFolder))
        {
            Directory.CreateDirectory(fileFolder);
        }

        try
        {
            for (int i = 0; i < formFile.Files!.Count; i++)
            {
                string fileName = formFile.Files[i].FileName;
                string absolutePath = Path.Combine(fileFolder, formFile.Files[i].FileName);

                if (System.IO.File.Exists(absolutePath))
                {
                    throw new Exception("檔案名稱重複，請再次確認 !");
                }

                using (FileStream stream = new FileStream(absolutePath, FileMode.Create))
                {
                    formFile.Files[i].CopyTo(stream);
                }

                fileList.Add(new UploadFilesDTO()
                {
                    FileName = fileName,
                    FilePath = filePath + "\\" + fileName,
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

    public bool SaveCerttificateFile(FormFilesDTO formFiles, int personalInfoId, int certtificateId)
    {
        try
        {
            var certificate = _certificateRepository.GetById(certtificateId);

            if (certificate == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(certificate.Path))
            {
                string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, certificate.Path);
                if (System.IO.File.Exists(fileFolder))
                {
                    System.IO.File.Delete(fileFolder);
                }
            }

            string fileName = "PersonalInfoFiles";
            string filePath = Path.Combine(fileName, personalInfoId.ToString());

            List<UploadFilesDTO> uploadFilesDTOs = UploadFile(filePath, formFiles);
            if (uploadFilesDTOs.Count > 0)
            {
                foreach (var file in uploadFilesDTOs)
                {
                    certificate.FileName = file.FileName;
                    certificate.UploadDate = file.UploadDate;
                    certificate.Path = file.FilePath;

                    _certificateRepository.Update(certificate);
                }

                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

}
