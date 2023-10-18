using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class TakeLeaveTypeRepository: ITakeLeaveTypeRepository
{
    private readonly StaffOpsPortalContext _context;

    public TakeLeaveTypeRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public IEnumerable<TakeLeaveType> GetByCondition(Expression<Func<TakeLeaveType, bool>> condition)
    {
        return _context.TakeLeaveType.Where(condition).ToList();
    }
}
