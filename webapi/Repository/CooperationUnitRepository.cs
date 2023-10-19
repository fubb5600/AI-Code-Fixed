using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class CooperationUnitRepository: ICooperationUnitRepository
{
    private readonly StaffOpsPortalContext _context;

    public CooperationUnitRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public IEnumerable<CooperationUnit> GetByCondition(Expression<Func<CooperationUnit, bool>> condition)
    {
        return _context.CooperationUnit.Where(condition).ToList();
    }
}
