using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class FamilyBackgroundRepository: IFamilyBackgroundRepository
{
    private readonly StaffOpsPortalContext _context;

    public FamilyBackgroundRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public FamilyBackground? GetById(int id)
    {
        return _context.FamilyBackground.Find(id);
    }

    public IEnumerable<FamilyBackground> GetByCondition(Expression<Func<FamilyBackground, bool>> condition)
    {
        return _context.FamilyBackground.Where(condition).ToList();
    }

    public void Add(FamilyBackground family)
    {
        _context.FamilyBackground.Add(family);
        _context.SaveChanges();
    }

    public void Update(FamilyBackground family)
    {
        _context.FamilyBackground.Update(family);
        _context.SaveChanges();
    }

    public void Delete(FamilyBackground family)
    {
        _context.Remove(family);
        _context.SaveChanges();
    }

    public void Delete(List<FamilyBackground> familys)
    {
        _context.RemoveRange(familys);
        _context.SaveChanges();
    }
}
