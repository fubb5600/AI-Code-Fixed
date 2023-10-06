using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class SignInRepository: ISignInRepository
    {
        private readonly StaffOpsPortalContext _context;

        public SignInRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public SignIn? GetById(int id)
        {
            return _context.SignIn.Find(id);
        }

        public IEnumerable<SignIn> GetByCondition(Expression<Func<SignIn, bool>> condition)
        {
            return _context.SignIn.Include(user => user.UserInfo)
                .Where(condition).ToList();
        }

        public void Add(SignIn signIn)
        {            
            _context.SignIn.Add(signIn);
            _context.SaveChanges();
        }

        public void Update(SignIn signIn)
        {
            _context.SignIn.Update(signIn);
            _context.SaveChanges();
        }

        public void Delete(SignIn signIn)
        {
            _context.Remove(signIn);
            _context.SaveChanges();
        }
    }
}

