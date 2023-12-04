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

    public CooperationUnit? GetById(int id)
    {
        return _context.CooperationUnit.Find(id);
    }

    public IEnumerable<CooperationUnit> GetByCondition(Expression<Func<CooperationUnit, bool>> condition)
    {
        return _context.CooperationUnit.Where(condition).ToList();
    }

    public void Add(CooperationUnit unit)
    {
        _context.CooperationUnit.Add(unit);
        _context.SaveChanges();
    }

    public void Update(CooperationUnit unit)
    {
        _context.CooperationUnit.Update(unit);
        _context.SaveChanges();
    }

    public void Delete(CooperationUnit unit)
    {
        _context.Remove(unit);
        _context.SaveChanges();
    }
}
