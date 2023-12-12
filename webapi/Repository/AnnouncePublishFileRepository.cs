using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class AnnouncePublishFileRepository: IAnnouncePublishFileRepository
{
    private readonly StaffOpsPortalContext _context;

    public AnnouncePublishFileRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public AnnouncePublishFile? GetById(int id)
    {
        return _context.AnnouncePublishFile.Find(id);
    }

    public IEnumerable<AnnouncePublishFile> GetByCondition(Expression<Func<AnnouncePublishFile, bool>> condition)
    {
        return _context.AnnouncePublishFile.Where(condition).ToList();
    }

    public void Add(AnnouncePublishFile file)
    {
        _context.AnnouncePublishFile.Add(file);
        _context.SaveChanges();
    }

    public void Delete(AnnouncePublishFile file)
    {
        _context.Remove(file);
        _context.SaveChanges();
    }
}
