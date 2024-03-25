using Microsoft.EntityFrameworkCore;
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
            return _context.Authority
                .Include(page => page.PageFunction)
                .Include(group => group.Group)
                .Where(condition).ToList();
        }

        public void Add(Authority auth)
        {
            _context.Authority.Add(auth);
            _context.SaveChanges();
        }

        public void AddRange(List<Authority> auth)
        {
            _context.Authority.AddRange(auth);
            _context.SaveChanges();
        }

        public void Update(Authority auth)
        {
            _context.Authority.Update(auth);
            _context.SaveChanges();
        }

        public void Delete(Authority auth)
        {
            _context.Remove(auth);
            _context.SaveChanges();
        }
    }
}
