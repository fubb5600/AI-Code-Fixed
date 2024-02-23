using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IProjectManagementRepository
{
    ProjectManagement? GetById(int id);
    IEnumerable<ProjectManagement> GetByCondition(Expression<Func<ProjectManagement, bool>> condition);
    void Add(ProjectManagement project);
    void Update(ProjectManagement project);
    void Delete(ProjectManagement project);
}
