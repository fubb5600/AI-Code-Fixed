using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class TakeLeaveRepository: ITakeLeaveRepository
{
    private readonly StaffOpsPortalContext _context;

    public TakeLeaveRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public TakeLeave? GetById(int id)
    {
        return _context.TakeLeave.Find(id);
    }

    public IEnumerable<TakeLeave> GetByCondition(Expression<Func<TakeLeave, bool>> condition)
    {
        return _context.TakeLeave
            .Include(user => user.UserInfo)
            .Include(rule => rule.TakeLeaveDaysRule)
            .ThenInclude(type => type!.TakeLeaveType)
            .Where(condition).ToList();
    }

    public void Add(TakeLeave leave)
    {
        _context.TakeLeave.Add(leave);
        _context.SaveChanges();
    }

    public void Update(TakeLeave leave)
    {
        _context.TakeLeave.Update(leave);
        _context.SaveChanges();
    }

    public void Delete(TakeLeave leave)
    {
        _context.Remove(leave);
        _context.SaveChanges();
    }
}


