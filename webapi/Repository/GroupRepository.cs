using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class GroupRepository: IGroupRepository
{
    private readonly StaffOpsPortalContext _context;

    public GroupRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public Group? GetById(int id)
    {
        return _context.Group.Find(id);
    }

    public IEnumerable<Group> GetByCondition(Expression<Func<Group, bool>> condition)
    {
        return _context.Group
            .Include(auth => auth.Authority)
            .Where(condition).ToList();
    }
}
