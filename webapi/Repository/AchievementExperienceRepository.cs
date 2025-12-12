using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class AchievementExperienceRepository: IAchievementExperienceRepository
{
    private readonly StaffOpsPortalContext _context;

    public AchievementExperienceRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public AchievementExperience? GetById(int id)
    {
        return _context.AchievementExperience.Find(id);
    }

    public IEnumerable<AchievementExperience> GetByCondition(Expression<Func<AchievementExperience, bool>> condition)
    {
        return _context.AchievementExperience.Where(condition).ToList();
    }

    public void Add(AchievementExperience achieve)
    {
        _context.AchievementExperience.Add(achieve);
        _context.SaveChanges();
    }

    public void Update(AchievementExperience achieve)
    {
        _context.AchievementExperience.Update(achieve);
        _context.SaveChanges();
    }

    public void Delete(AchievementExperience achieve)
    {
        _context.Remove(achieve);
        _context.SaveChanges();
    }

    public void Delete(List<AchievementExperience> achieves)
    {
        _context.RemoveRange(achieves);
        _context.SaveChanges();
    }
}
