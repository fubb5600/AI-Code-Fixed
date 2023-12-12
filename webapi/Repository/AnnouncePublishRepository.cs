using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class AnnouncePublishRepository: IAnnouncePublishRepository
{
    private readonly StaffOpsPortalContext _context;

    public AnnouncePublishRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public AnnouncePublish? GetById(int id)
    {
        return _context.AnnouncePublish.Find(id);
    }

    public IEnumerable<AnnouncePublish> GetByCondition(Expression<Func<AnnouncePublish, bool>> condition)
    {
        IQueryable<AnnouncePublish> result = _context.AnnouncePublish
             .Include(file => file.AnnouncePublishFile);

        return result.Where(condition).ToList();
    }

    public void Add(AnnouncePublish annex)
    {
        _context.AnnouncePublish.Add(annex);
        _context.SaveChanges();
    }

    public void Update(AnnouncePublish annex)
    {
        _context.AnnouncePublish.Update(annex);
        _context.SaveChanges();
    }

    public void Delete(AnnouncePublish annex)
    {
        _context.Remove(annex);
        _context.SaveChanges();
    }

}
