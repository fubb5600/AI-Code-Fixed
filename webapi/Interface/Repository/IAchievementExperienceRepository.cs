using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IAchievementExperienceRepository
{
    AchievementExperience? GetById(int id);
    IEnumerable<AchievementExperience> GetByCondition(Expression<Func<AchievementExperience, bool>> condition);
    void Add(AchievementExperience achieve);
    void Update(AchievementExperience achieve);
    void Delete(AchievementExperience achieve);

    void Delete(List<AchievementExperience> achieves);
}
