using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IAuthorityRepository
    {
        Authority? GetById(int id);
        IEnumerable<Authority> GetByCondition(Expression<Func<Authority, bool>> condition);
    }
}
