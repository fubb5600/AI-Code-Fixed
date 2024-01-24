using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class RequestApprovalRepository: IRequestApprovalRepository
{
    private readonly StaffOpsPortalContext _context;

    public RequestApprovalRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public RequestApproval? GetById(int id)
    {
        return _context.RequestApproval.Find(id);
    }

    public IEnumerable<RequestApproval> GetByCondition(Expression<Func<RequestApproval, bool>> condition)
    {
        IQueryable<RequestApproval> result = _context.RequestApproval;

        return result.Where(condition).ToList();
    }

    public void Add(RequestApproval request)
    {
        _context.RequestApproval.Add(request);
        _context.SaveChanges();
    }

    public void Update(RequestApproval request)
    {
        _context.RequestApproval.Update(request);
        _context.SaveChanges();
    }

    public void Delete(RequestApproval request)
    {
        _context.Remove(request);
        _context.SaveChanges();
    }
} 
