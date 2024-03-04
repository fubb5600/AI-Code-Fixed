using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ICompanyBenefitsRepository
{
    CompanyBenefits? GetById(int id);
    IEnumerable<CompanyBenefits> GetByCondition(Expression<Func<CompanyBenefits, bool>> condition);
    void Add(CompanyBenefits benefits);
    void Update(CompanyBenefits benefits);
    void Delete(CompanyBenefits benefits);
}
