using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface ITakeLeaveTypeRepository
    {
        IEnumerable<TakeLeaveType> GetByCondition(Expression<Func<TakeLeaveType, bool>> condition);
    }
}
