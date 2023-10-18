using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ITakeLeaveRepository
{
    TakeLeave? GetById(int id);
    IEnumerable<TakeLeave> GetByCondition(Expression<Func<TakeLeave, bool>> condition);
    void Add(TakeLeave leave);
    void Update(TakeLeave leave);
    void Delete(TakeLeave leave);
}
