using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class StampTypeFileRepository: IStampTypeFileRepository
{
    private readonly StaffOpsPortalContext _context;

    public StampTypeFileRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public StampTypeFile? GetById(int id)
    {
        return _context.StampTypeFile.Find(id);
    }

    public IEnumerable<StampTypeFile> GetByCondition(Expression<Func<StampTypeFile, bool>> condition)
    {
        return _context.StampTypeFile.Where(condition).ToList();
    }

    public void Add(StampTypeFile file)
    {
        _context.StampTypeFile.Add(file);
        _context.SaveChanges();
    }

    public void Delete(StampTypeFile file)
    {
        _context.Remove(file);
        _context.SaveChanges();
    }
}
