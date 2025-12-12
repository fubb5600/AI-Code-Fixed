using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class WorkExperienceRepository: IWorkExperienceRepository
{
    private readonly StaffOpsPortalContext _context;

    public WorkExperienceRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public  WorkExperience? GetById(int id)
    {
        return _context. WorkExperience.Find(id);
    }

    public IEnumerable<WorkExperience> GetByCondition(Expression<Func<WorkExperience, bool>> condition)
    {
        return _context. WorkExperience.Where(condition).ToList();
    }

    public void Add(WorkExperience work)
    {
        _context. WorkExperience.Add(work);
        _context.SaveChanges();
    }

    public void Update(WorkExperience work)
    {
        _context. WorkExperience.Update(work);
        _context.SaveChanges();
    }

    public void Delete(WorkExperience work)
    {
        _context.Remove(work);
        _context.SaveChanges();
    }

    public void Delete(List<WorkExperience> works)
    {
        _context.RemoveRange(works);
        _context.SaveChanges();
    }
}
