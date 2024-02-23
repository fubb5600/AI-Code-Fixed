using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class ProjectManagementRepository : IProjectManagementRepository
{
    private readonly StaffOpsPortalContext _context;

    public ProjectManagementRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public ProjectManagement? GetById(int id)
    {
        return _context.ProjectManagement.Find(id);
    }

    public IEnumerable<ProjectManagement> GetByCondition(Expression<Func<ProjectManagement, bool>> condition)
    {
        return _context.ProjectManagement.
            Include(user => user.UserInfo)
            .Where(condition).ToList();
    }

    public void Add(ProjectManagement project)
    {
        _context.ProjectManagement.Add(project);
        _context.SaveChanges();
    }

    public void Update(ProjectManagement project)
    {
        _context.ProjectManagement.Update(project);
        _context.SaveChanges();
    }

    public void Delete(ProjectManagement project)
    {
        _context.Remove(project);
        _context.SaveChanges();
    }
}
