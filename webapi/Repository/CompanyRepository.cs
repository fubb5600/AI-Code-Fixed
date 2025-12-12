using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly StaffOpsPortalContext _context;

        public CompanyRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public Company? GetById(int id)
        {
            return _context.Company.Find(id);
        }

        public IEnumerable<Company> GetByCondition(Expression<Func<Company, bool>> condition)
        {
            return _context.Company.Where(condition).ToList();
        }
    }
}
