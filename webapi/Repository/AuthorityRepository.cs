using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class AuthorityRepository: IAuthorityRepository
    {
        private readonly StaffOpsPortalContext _context;

        public AuthorityRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public Authority? GetById(int id)
        {
            return _context.Authority.Find(id);
        }

        public IEnumerable<Authority> GetByCondition(Expression<Func<Authority, bool>> condition)
        {
            return _context.Authority.Where(condition).ToList();
        }
    }
}
