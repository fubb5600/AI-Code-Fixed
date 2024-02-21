using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class StampApplyRepository: IStampApplyRepository
{
    private readonly StaffOpsPortalContext _context;

    public StampApplyRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public StampApply? GetById(int id)
    {
        return _context.StampApply.Find(id);
    }

    public IEnumerable<StampApply> GetByCondition(Expression<Func<StampApply, bool>> condition)
    {
        return _context.StampApply
            .Include(user => user.UserInfo)
            .Include(unit => unit.CooperationUnit)
            .Include(stamp => stamp.StampType)
            .Include(file => file.StampApplyFile)
            .Include(doc => doc.DocumentType)     
            .Where(condition).ToList();
    }

    public void Add(StampApply StampApply)
    {
        _context.StampApply.Add(StampApply);
        _context.SaveChanges();
    }

    public void Update(StampApply StampApply)
    {
        _context.StampApply.Update(StampApply);
        _context.SaveChanges();
    }

    public void Delete(StampApply StampApply)
    {
        _context.Remove(StampApply);
        _context.SaveChanges();
    }
}
