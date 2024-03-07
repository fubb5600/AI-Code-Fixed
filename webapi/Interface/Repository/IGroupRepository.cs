using System.Linq.Expressions;
using System.Text.RegularExpressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IGroupRepository
{
    Models.Group? GetById(int id);
    IEnumerable<Models.Group> GetByCondition(Expression<Func<Models.Group, bool>> condition);
}
