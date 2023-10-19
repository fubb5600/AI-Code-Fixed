using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ICooperationUnitRepository
{
    IEnumerable<CooperationUnit> GetByCondition(Expression<Func<CooperationUnit, bool>> condition);
}
