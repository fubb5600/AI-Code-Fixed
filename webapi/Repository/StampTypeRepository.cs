using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class StampTypeRepository: IStampTypeRepository
{
    private readonly StaffOpsPortalContext _context;

    public StampTypeRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }


    public IEnumerable<StampType> GetByCondition(Expression<Func<StampType, bool>> condition)
    {
        IQueryable<StampType> result = _context.StampType;

        return result.Where(condition).ToList();
    }
}
