using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IAnnualLeaveRuleRepository
    {
        AnnualLeaveRule? GetById(int id);
        IEnumerable<AnnualLeaveRule> GetByCondition(Expression<Func<AnnualLeaveRule, bool>> condition);
    }
}
