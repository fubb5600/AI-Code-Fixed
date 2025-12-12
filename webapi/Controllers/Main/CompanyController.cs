using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Controllers.Main
{
    [Route("api/Main/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyController(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        /// <summary>
        /// 取得 公司
        /// </summary>
        /// <returns>查詢結果</returns>
        [HttpGet]
        public IActionResult Get()
        {
            var companys = _companyRepository.GetByCondition(item => true);

            return Ok(companys ?? Enumerable.Empty<Company>());
        }
    }
}
