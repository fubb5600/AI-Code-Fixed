using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class AnnualLeaveRuleRepository: IAnnualLeaveRuleRepository
{
    private readonly StaffOpsPortalContext _context;

    public AnnualLeaveRuleRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public AnnualLeaveRule? GetById(int id)
    {
        return _context.AnnualLeaveRule.Find(id);
    }

    public IEnumerable<AnnualLeaveRule> GetByCondition(Expression<Func<AnnualLeaveRule, bool>> condition)
    {
        return _context.AnnualLeaveRule
            .Where(condition).ToList();
    }
}
