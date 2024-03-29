using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class SettlementRepository: ISettlementRepository
{
    private readonly StaffOpsPortalContext _context;

    public SettlementRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public Settlement? GetById(int id)
    {
        return _context.Settlement.Find(id);
    }

    public IEnumerable<Settlement> GetByCondition(Expression<Func<Settlement, bool>> condition)
    {
        return _context.Settlement.Where(condition).ToList();
    }

    public void Add(Settlement set)
    {
        _context.Settlement.Add(set);
        _context.SaveChanges();
    }

    public void Update(Settlement set)
    {
        _context.Settlement.Update(set);
        _context.SaveChanges();
    }

    public void Delete(Settlement set)
    {
        _context.Remove(set);
        _context.SaveChanges();
    }
}
