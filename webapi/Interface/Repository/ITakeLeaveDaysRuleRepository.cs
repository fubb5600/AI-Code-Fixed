using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ITakeLeaveDaysRuleRepository
{
    TakeLeaveDaysRule? GetById(int id);
    IEnumerable<TakeLeaveDaysRule> GetByCondition(Expression<Func<TakeLeaveDaysRule, bool>> condition);
    void Add(TakeLeaveDaysRule rule);
    void Update(TakeLeaveDaysRule rule);
    void Delete(TakeLeaveDaysRule rule);
}
