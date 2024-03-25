using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;


[ApiController]
[Route("api/Main/[controller]")]
public class PersonalInfoController : ControllerBase
{
    private readonly IPersonalInfoRepository _personalInfoRepository;
    private readonly IWorkExperienceRepository _workExperienceRepository;
    private readonly IAchievementExperienceRepository _achievementExperienceRepository;
    private readonly ICertificateRepository _certificateRepository;
    private readonly IFamilyBackgroundRepository _familyBackgroundRepository;
    private readonly ISkillRecordRepository _skillRecordRepository;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IMapper _mapper;
    private readonly TokenService _tokenService;
    private readonly FileManagementService _fileManagementService;
    private readonly DownloadManagementService _downloadManagementService;

    public PersonalInfoController(IPersonalInfoRepository personalInfoRepository, IWorkExperienceRepository workExperienceRepository, IAchievementExperienceRepository achievementExperienceRepository, ICertificateRepository certificateRepository, IFamilyBackgroundRepository familyBackgroundRepository, ISkillRecordRepository skillRecordRepository, TokenService tokenService, FileManagementService fileManagementService, DownloadManagementService downloadManagementService, IWebHostEnvironment webHostEnvironment, IMapper mapper)
    {
        _personalInfoRepository = personalInfoRepository;
        _workExperienceRepository = workExperienceRepository;
       _achievementExperienceRepository = achievementExperienceRepository;
        _certificateRepository = certificateRepository;
        _familyBackgroundRepository = familyBackgroundRepository;
        _skillRecordRepository = skillRecordRepository;
        _tokenService = tokenService;
        _fileManagementService = fileManagementService;
        _downloadManagementService = downloadManagementService;
        _webHostEnvironment = webHostEnvironment;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 個人資料管理
    /// </summary>
    /// <param name="query">查詢條件</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] PersonalInfoQueryViewModel query)
    {
        UserDTO userDTO = _tokenService.GetUser(User);

        Expression<Func<PersonalInfo, bool>> condition = item => true;

        if (query.Role == 3)
        {
            condition = condition.And(item => item.UserInfoId == userDTO.UserInfoId);
        }
        if (!string.IsNullOrEmpty(query.EnglishName))
        {
            condition = condition.And(item => item.UserInfo!.EnglishName == query.EnglishName);
        }

        var personalInfo = _personalInfoRepository.GetByCondition(condition);

        return Ok(personalInfo ?? Enumerable.Empty<PersonalInfo>());
    }

    /// <summary>
    /// 新增 個人資料管理
    /// </summary>
    /// <param name="request">個人資料管理模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 5)]
    public IActionResult Post([FromBody] PersonalInfoViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                PersonalInfo personalInfo = _mapper.Map<PersonalInfo>(request);

                _personalInfoRepository.Add(personalInfo);

                return StatusCode(201, personalInfo.Id);
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 個人資料管理
    /// </summary>
    /// <param name="request">個人資料管理模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 6)]
    public IActionResult Put([FromBody] PersonalInfoViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var personalInfo = _personalInfoRepository.GetById(request.Id);

                if (personalInfo == null)
                {
                    return NotFound("沒有該筆資料");
                }

                personalInfo.Gender = request.Gender;
                personalInfo.BloodType = request.BloodType;
                personalInfo.Birth = request.Birth;
                personalInfo.MaritalStatus = request.MaritalStatus;
                personalInfo.IDNo = request.IDNo;
                personalInfo.MobilePhone = request.MobilePhone;
                personalInfo.ResidenceAddr = request.ResidenceAddr;
                personalInfo.Address = request.Address;
                personalInfo.EmergencyContact = request.EmergencyContact;
                personalInfo.Relationships = request.Relationships;
                personalInfo.HomePhone = request.HomePhone;
                personalInfo.CellPhone = request.CellPhone;
                personalInfo.CollegeGraduated = request.CollegeGraduated;
                personalInfo.Department = request.Department;
                personalInfo.Degree = request.Degree;
                personalInfo.GraduationOrNot = request.GraduationOrNot;
                personalInfo.EnrollmentDate = request.EnrollmentDate;
                personalInfo.WithdrawalDate = request.WithdrawalDate;
                personalInfo.Memo = request.Memo;
                personalInfo.UserInfoId = request.UserInfoId;

                _personalInfoRepository.Update(personalInfo);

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
    /// 取得 附件
    /// </summary>
    /// <param name="FilePath">附件路徑</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetFile")]
    public IActionResult GetFile(string FilePath)
    {
        string graduationFile = _downloadManagementService.DownloadFile(FilePath);

        string[] fileInfo = graduationFile.Split('@');
        if (fileInfo.Length > 0)
        {
            return PhysicalFile(fileInfo[0], fileInfo[1]);
        }

        return BadRequest();
    }

    /// <summary>
    /// 新增 附件
    /// </summary>
    /// <param name="request">附件模型</param>
    /// <returns>新增結果</returns>
    [HttpPost("UploadFile")]
    public IActionResult UploadFile([FromForm] FileViewModel request)
    {
        try
        {
            if (request.Id > 0 && request.FormFilesDTO != null)
            {
                var personalInfo = _personalInfoRepository.GetById(request.Id);

                if (personalInfo == null)
                {
                    return NotFound("沒有該筆資料");
                }

                if (!string.IsNullOrEmpty(personalInfo.Path))
                {
                    string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, personalInfo.Path);
                    if (System.IO.File.Exists(fileFolder))
                    {
                        System.IO.File.Delete(fileFolder);
                    }
                }


                string fileName = "PersonalInfoFiles";
                string filePath = Path.Combine(fileName, request.Id.ToString());

                List<UploadFilesDTO> uploadFilesDTOs = _fileManagementService.UploadFile(filePath, request.FormFilesDTO);
                if (uploadFilesDTOs.Count > 0)
                {
                    foreach (var file in uploadFilesDTOs)
                    {
                        personalInfo.FileName = file.FileName;
                        personalInfo.UploadDate = file.UploadDate;
                        personalInfo.Path = file.FilePath;

                        _personalInfoRepository.Update(personalInfo);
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

    /// <summary>
    /// 新增 個人背景及專業
    /// </summary>
    /// <param name="request">個人背景及專業模型</param>
    /// <returns>新增結果</returns>
    [HttpPost("Background")]
    public IActionResult PostBackground([FromForm] PersonalInfoBackgroundViewModel request)
    {
        try
        {
            bool isSaveFile = false; 

            if (request.PersonalInfoId > 0)
            {
                if (request.WorkExperience.Count > 0)
                {
                    foreach (var work in request.WorkExperience)
                    {
                        var isWork = _workExperienceRepository.GetById(work.Id);

                        if (isWork == null)
                        {
                            WorkExperience workExperience = _mapper.Map<WorkExperience>(work);
                            workExperience.PersonalInfoId = request.PersonalInfoId;

                            _workExperienceRepository.Add(workExperience);
                        }
                        else
                        {
                            isWork.StartDate = work.StartDate; 
                            isWork.EndDate = work.EndDate;
                            isWork.ServiceUnit = work.ServiceUnit;
                            isWork.Position = work.Position;

                            _workExperienceRepository.Update(isWork);
                        }    
                    }
                }
                if (request.FamilyBackground.Count > 0)
                {
                    foreach (var family in request.FamilyBackground)
                    {
                        var isFamily = _familyBackgroundRepository.GetById(family.Id);

                        if (isFamily == null)
                        {
                            FamilyBackground familyBackground = _mapper.Map<FamilyBackground>(family);
                            familyBackground.PersonalInfoId = request.PersonalInfoId;

                            _familyBackgroundRepository.Add(familyBackground);
                        }
                        else
                        {
                            isFamily.RelativeTitle = family.RelativeTitle;
                            isFamily.Job = family.Job;
                            isFamily.Name = family.Name;

                            _familyBackgroundRepository.Update(isFamily);
                        }
                    }
                }
                if (request.AchievementExperience.Count > 0)
                {
                    foreach (var achieve in request.AchievementExperience)
                    {
                        var isAchieve = _achievementExperienceRepository.GetById(achieve.Id);

                        if (isAchieve == null)
                        {
                            AchievementExperience achievementExperience = _mapper.Map<AchievementExperience>(achieve);
                            achievementExperience.PersonalInfoId = request.PersonalInfoId;

                            _achievementExperienceRepository.Add(achievementExperience);
                        }
                        else
                        {
                            isAchieve.ServiceObject = achieve.ServiceObject;
                            isAchieve.ProjectName = achieve.ProjectName;
                            isAchieve.Role = achieve.Role;
                            isAchieve.ProjectDate = achieve.ProjectDate;

                            _achievementExperienceRepository.Update(isAchieve);
                        }    
                    }
                }
                if (request.SkillRecord.Count > 0)
                {
                    foreach (var ski in request.SkillRecord)
                    {
                        var isSkill = _skillRecordRepository.GetById(ski.Id);

                        if (isSkill == null)
                        {
                            SkillRecord skill = _mapper.Map<SkillRecord>(ski);
                            skill.PersonalInfoId = request.PersonalInfoId;

                            _skillRecordRepository.Add(skill);
                        }
                        else
                        {
                            isSkill.TechnicalSkill = ski.TechnicalSkill;

                            _skillRecordRepository.Update(isSkill);
                        }
                    }
                }
                if (request.Certificate.Count > 0)
                {
                    foreach (var cert in request.Certificate)
                    {
                        var isCertificate = _certificateRepository.GetById(cert.Id);

                        if (isCertificate == null)
                        {
                            Certificate certtificate = _mapper.Map<Certificate>(cert);
                            certtificate.FileName = string.Empty;
                            certtificate.Path = string.Empty;
                            certtificate.PersonalInfoId = request.PersonalInfoId;

                            _certificateRepository.Add(certtificate);

                            if (cert.FormFilesDTO != null)
                            {
                                isSaveFile = SaveCerttificateFile(cert.FormFilesDTO, request.PersonalInfoId, certtificate.Id);
                                if (!isSaveFile)
                                {
                                    return BadRequest("證照儲存失敗");
                                }
                            }
                        }
                        else
                        {
                            isCertificate.UploadDate = cert.UploadDate;
                            isCertificate.Path = cert.Path;
                            isCertificate.FileName = cert.FileName;
                            isCertificate.CertificateName = cert.CertificateName;

                            _certificateRepository.Update(isCertificate);

                            if (cert.FormFilesDTO != null)
                            {
                                isSaveFile = SaveCerttificateFile(cert.FormFilesDTO, request.PersonalInfoId, isCertificate.Id);
                                if (!isSaveFile)
                                {
                                    return BadRequest("證照儲存失敗");
                                }
                            }
                        }                        
                    }
                }

                return StatusCode(201, "新增成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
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

            List<UploadFilesDTO> uploadFilesDTOs = _fileManagementService.UploadFile(filePath, formFiles);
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
    ///// <summary>
    ///// 刪除 個人資料管理
    ///// </summary>
    ///// <param name="request">個人資料管理Id</param> 
    ///// <returns>刪除結果</returns>
    //[HttpDelete]
    //public IActionResult Delete(DeleteViewModel request)
    //{
    //    if (request.Id.Count > 0)
    //    {
    //        foreach (int id in request.Id)
    //        {
    //            var personalInfo = _personalInfoRepository.GetById(id);

    //            if (personalInfo == null)
    //            {
    //                return NotFound("沒有該筆資料");
    //            }

    //            var personalInfoFile = _PersonalInfoFileRepository.GetByCondition(item => item.PersonalInfoId == id);
    //            if (personalInfoFile != null)
    //            {
    //                foreach (var file in personalInfoFile)
    //                {
    //                    string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, "PersonalInfoFiles", file.PersonalInfoId.ToString());

    //                    if (Directory.Exists(fileFolder))
    //                    {
    //                        Directory.Delete(fileFolder, true);
    //                    }

    //                    _personalInfoFileRepository.Delete(file);
    //                }
    //            }

    //            _personalInfoRepository.Delete(PersonalInfo);
    //        }

    //        return Ok("刪除成功");
    //    }

    //    return BadRequest();
    //}
}
