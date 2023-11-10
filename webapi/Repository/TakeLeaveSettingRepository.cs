using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class TakeLeaveSettingRepository: ITakeLeaveSettingRepository
{
    private readonly StaffOpsPortalContext _context;

    public TakeLeaveSettingRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public TakeLeaveSetting? GetById(int id)
    {
        return _context.TakeLeaveSetting.Find(id);
    }

    public IEnumerable<TakeLeaveSetting> GetByCondition(Expression<Func<TakeLeaveSetting, bool>> condition)
    {
        return _context.TakeLeaveSetting
            .Include(user => user.UserInfo)
            .Include(rule => rule.TakeLeaveDaysRule)
            .Include(rule => rule.AnnualLeaveRule)
            .Where(condition).ToList();
    }

    public void Add(TakeLeaveSetting annual)
    {
        _context.TakeLeaveSetting.Add(annual);
        _context.SaveChanges();
    }

    public void Update(TakeLeaveSetting annual)
    {
        _context.TakeLeaveSetting.Update(annual);
        _context.SaveChanges();
    }

    public void Delete(TakeLeaveSetting annual)
    {
        _context.Remove(annual);
        _context.SaveChanges();
    }
}
