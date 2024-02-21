using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class StampApplyFileRepository: IStampApplyFileRepository
{
    private readonly StaffOpsPortalContext _context;

    public StampApplyFileRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public StampApplyFile? GetById(int id)
    {
        return _context.StampApplyFile.Find(id);
    }

    public IEnumerable<StampApplyFile> GetByCondition(Expression<Func<StampApplyFile, bool>> condition)
    {
        return _context.StampApplyFile.Where(condition).ToList();
    }

    public void Add(StampApplyFile file)
    {
        _context.StampApplyFile.Add(file);
        _context.SaveChanges();
    }

    public void Delete(StampApplyFile file)
    {
        _context.Remove(file);
        _context.SaveChanges();
    }
}
