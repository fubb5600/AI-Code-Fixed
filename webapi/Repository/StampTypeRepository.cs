using Microsoft.EntityFrameworkCore;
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

    public StampType? GetById(int id)
    {
        return _context.StampType.Find(id);
    }

    public IEnumerable<StampType> GetByCondition(Expression<Func<StampType, bool>> condition)
    {
        IQueryable<StampType> result = _context.StampType
            .Include(user => user.UserInfo);

        return result.Where(condition).ToList();
    }

    public void Add(StampType stamp)
    {
        _context.StampType.Add(stamp);
        _context.SaveChanges();
    }

    public void Update(StampType stamp)
    {
        _context.StampType.Update(stamp);
        _context.SaveChanges();
    }

    public void Delete(StampType stamp)
    {
        _context.Remove(stamp);
        _context.SaveChanges();
    }
}
