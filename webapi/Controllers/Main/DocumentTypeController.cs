using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class DocumentTypeController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IDocumentTypeRepository _documentTypeRepository;
    private readonly IMapper _mapper;

    public DocumentTypeController(TokenService tokenService, IDocumentTypeRepository documentTypeRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _documentTypeRepository = documentTypeRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 文書類別
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        var documentType = _documentTypeRepository.GetByCondition(item => true);

        return Ok(documentType ?? Enumerable.Empty<DocumentType>());
    }

    /// <summary>
    /// 新增 文書類別
    /// </summary>
    /// <param name="request">文書類別模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 41)]
    public IActionResult Post([FromBody] DocumentTypeViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                DocumentType documentType = _mapper.Map<DocumentType>(request);
                documentType.UserInfoId = userDTO.UserInfoId;

                _documentTypeRepository.Add(documentType);

                return StatusCode(201,"新增成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 文書類別
    /// </summary>
    /// <param name="request">文書類別模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 43)]
    public IActionResult Put([FromBody] DocumentTypeViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var documentType = _documentTypeRepository.GetById(request.Id);

                if (documentType == null)
                {
                    return NotFound("沒有該筆資料");
                }

                documentType.UserInfoId = userDTO.UserInfoId;
                documentType.TypeName = request.TypeName;
                documentType.Memo = request.Memo;

                _documentTypeRepository.Update(documentType);

                return Ok("更新成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 刪除 文書類別
    /// </summary>
    /// <param name="request">文書類別Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 45)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var documentType = _documentTypeRepository.GetById(id);

                if (documentType == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _documentTypeRepository.Delete(documentType);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
