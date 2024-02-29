using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class StampTypeFileController : ControllerBase
{
    private readonly FileManagementService _fileManagementService;
    private readonly DownloadManagementService _downloadManagementService;
    private readonly IStampTypeFileRepository _stampTypeFileRepository;
    private readonly IMapper _mapper;

    public StampTypeFileController(FileManagementService fileManagementService, DownloadManagementService downloadManagementService, IStampTypeFileRepository stampTypeFileRepository, IMapper mapper)
    {
        _fileManagementService = fileManagementService;
        _downloadManagementService = downloadManagementService;
        _stampTypeFileRepository = stampTypeFileRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 用印類別附件
    /// </summary>
    /// <param name="FilePath">附件路徑</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get(string FilePath)
    {
        string stampTypeFile = _downloadManagementService.DownloadFile(FilePath);

        string[] fileInfo = stampTypeFile.Split('@');
        if (fileInfo.Length > 0)
        {
            return PhysicalFile(fileInfo[0], fileInfo[1]);
        }

        return BadRequest();
    }

    /// <summary>
    /// 新增 用印類別附件
    /// </summary>
    /// <param name="request">用印類別附件模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromForm] FileViewModel request)
    {
        try
        {
            if (request.Id > 0 && request.FormFilesDTO != null)
            {
                string fileName = "StampTypeFiles";
                string filePath = Path.Combine(fileName, request.Id.ToString());

                List<UploadFilesDTO> uploadFilesDTOs = _fileManagementService.UploadFile(filePath, request.FormFilesDTO);
                if (uploadFilesDTOs.Count > 0)
                {
                    foreach (var file in uploadFilesDTOs)
                    {
                        StampTypeFile sampTypeFile = _mapper.Map<StampTypeFile>(file);
                        sampTypeFile.StampTypeId = request.Id;

                        _stampTypeFileRepository.Add(sampTypeFile);
                    }
                }
            }

            return StatusCode(201, "新增成功");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
