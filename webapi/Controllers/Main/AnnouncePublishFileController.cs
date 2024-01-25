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
public class AnnouncePublishFileController : ControllerBase
{
    private readonly FileManagementService _fileManagementService;
    private readonly DownloadManagementService _downloadManagementService;
    private readonly IAnnouncePublishFileRepository _announcePublishFileRepository;
    private readonly IMapper _mapper;

    public AnnouncePublishFileController(FileManagementService fileManagementService, DownloadManagementService downloadManagementService, IAnnouncePublishFileRepository announcePublishFileRepository, IMapper mapper)
    {
        _fileManagementService = fileManagementService;
        _downloadManagementService = downloadManagementService;
        _announcePublishFileRepository = announcePublishFileRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 公告附件
    /// </summary>
    /// <param name="FilePath">附件路徑</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get(string FilePath)
    {
        string announcePublishFile = _downloadManagementService.DownloadFile(FilePath);

        string[] fileInfo = announcePublishFile.Split('@');
        if (fileInfo.Length > 0)
        {
            return PhysicalFile(fileInfo[0], fileInfo[1]);
        }

        return BadRequest();
    }

    /// <summary>
    /// 新增 公告附件
    /// </summary>
    /// <param name="request">公告附件模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromForm] AnnouncePublishFileViewModel request)
    {
        try
        {
            if (request.Id > 0 && request.FormFilesDTO != null)
            {
                string fileName = "AnnouncePublishFiles";
                string filePath = Path.Combine(fileName, request.Id.ToString());

                List<UploadFilesDTO> uploadFilesDTOs = _fileManagementService.UploadFile(filePath, request.FormFilesDTO);
                if (uploadFilesDTOs.Count > 0)
                {
                    foreach (var file in uploadFilesDTOs)
                    {
                        AnnouncePublishFile announcePublishFile = _mapper.Map<AnnouncePublishFile>(file);
                        announcePublishFile.AnnouncePublishId = request.Id;

                        _announcePublishFileRepository.Add(announcePublishFile);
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
