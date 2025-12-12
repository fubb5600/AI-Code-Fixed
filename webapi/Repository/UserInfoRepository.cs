using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class UserInfoRepository: IUserInfoRepository
    {
        private readonly StaffOpsPortalContext _context;

        public  UserInfoRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public UserInfo? GetById(int id)
        {
            return _context.UserInfo.Find(id);
        }

        public IEnumerable<UserInfo> GetByCondition(Expression<Func<UserInfo, bool>> condition)
        {
            return _context.UserInfo.
                Include(group => group.Group).Include(company => company.Company).Where(condition).ToList();
        }

        public void Add(UserInfo user)
        {
            bool isDuplicate = _context.UserInfo.Any(v => v.Account == user.Account);
            if (isDuplicate)
            {
                throw new Exception("該身分已被註冊");
            }
            _context.UserInfo.Add(user);
            _context.SaveChanges();
        }

        public void Update(UserInfo user)
        {
            _context.UserInfo.Update(user);
            _context.SaveChanges();
        }

        public void Delete(UserInfo user)
        {
            _context.Remove(user);
            _context.SaveChanges();
        }
    }
}
