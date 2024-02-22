using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class FieldLocationRepository: IFieldLocationRepository
{
    private readonly StaffOpsPortalContext _context;

    public FieldLocationRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public FieldLocation? GetById(int id)
    {
        return _context.FieldLocation.Find(id);
    }

    public IEnumerable<FieldLocation> GetByCondition(Expression<Func<FieldLocation, bool>> condition)
    {
        return _context.FieldLocation.
            Include(user => user.UserInfo)
            .Where(condition).ToList();
    }

    public void Add(FieldLocation location)
    {
        _context.FieldLocation.Add(location);
        _context.SaveChanges();
    }

    public void Update(FieldLocation location)
    {
        _context.FieldLocation.Update(location);
        _context.SaveChanges();
    }

    public void Delete(FieldLocation location)
    {
        _context.Remove(location);
        _context.SaveChanges();
    }
}
