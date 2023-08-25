using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IUserInfoRepository
    {
        UserInfo? GetById(int id);
        IEnumerable<UserInfo> GetByCondition(Expression<Func<UserInfo, bool>> condition);
        void Add(UserInfo user);
        void Update(UserInfo user);
        void Delete(UserInfo user);
    }
}
