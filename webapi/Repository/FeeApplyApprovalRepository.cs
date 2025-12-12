using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class FeeApplyApprovalRepository: IFeeApplyApprovalRepository
{
    private readonly StaffOpsPortalContext _context;

    public FeeApplyApprovalRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public FeeApplyApproval? GetById(int id)
    {
        return _context.FeeApplyApproval.Find(id);
    }

    public IEnumerable<FeeApplyApproval> GetByCondition(Expression<Func<FeeApplyApproval, bool>> condition)
    {
        IQueryable<FeeApplyApproval> result = _context.FeeApplyApproval
            .Include(apply => apply.FeeApply!)
            .ThenInclude(user => user.UserInfo)
            .Include(apply => apply.FeeApply!)
            .ThenInclude(user => user.PaymentType)
            .Include(apply => apply.ProjectManagement);

        return result.Where(condition).ToList();
    }

    public void Add(FeeApplyApproval fee)
    {
        _context.FeeApplyApproval.Add(fee);
        _context.SaveChanges();
    }

    public void Update(FeeApplyApproval fee)
    {
        _context.FeeApplyApproval.Update(fee);
        _context.SaveChanges();
    }

    public void Delete(FeeApplyApproval fee)
    {
        _context.Remove(fee);
        _context.SaveChanges();
    }
} 
