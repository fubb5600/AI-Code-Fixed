using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class CompanyBenefitsRepository: ICompanyBenefitsRepository
{
    private readonly StaffOpsPortalContext _context;

    public CompanyBenefitsRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public CompanyBenefits? GetById(int id)
    {
        return _context.CompanyBenefits.Find(id);
    }

    public IEnumerable<CompanyBenefits> GetByCondition(Expression<Func<CompanyBenefits, bool>> condition)
    {
        return _context.CompanyBenefits.Where(condition).ToList();
    }

    public void Add(CompanyBenefits benefits)
    {
        _context.CompanyBenefits.Add(benefits);
        _context.SaveChanges();
    }

    public void Update(CompanyBenefits benefits)
    {
        _context.CompanyBenefits.Update(benefits);
        _context.SaveChanges();
    }

    public void Delete(CompanyBenefits benefits)
    {
        _context.Remove(benefits);
        _context.SaveChanges();
    }
}
