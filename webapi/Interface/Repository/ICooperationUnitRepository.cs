using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ICooperationUnitRepository
{
    CooperationUnit? GetById(int id);
    IEnumerable<CooperationUnit> GetByCondition(Expression<Func<CooperationUnit, bool>> condition);
    void Add(CooperationUnit unit);
    void Update(CooperationUnit unit);
    void Delete(CooperationUnit unit);
}
