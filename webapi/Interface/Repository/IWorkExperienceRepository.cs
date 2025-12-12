using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IWorkExperienceRepository
{
    WorkExperience? GetById(int id);
    IEnumerable<WorkExperience> GetByCondition(Expression<Func<WorkExperience, bool>> condition);
    void Add(WorkExperience work);
    void Update(WorkExperience work);
    void Delete(WorkExperience work);
    void Delete(List<WorkExperience> works);
}
