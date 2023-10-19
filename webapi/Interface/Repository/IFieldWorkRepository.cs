using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IFieldWorkRepository
{
    FieldWork? GetById(int id);
    IEnumerable<FieldWork> GetByCondition(Expression<Func<FieldWork, bool>> condition);
    void Add(FieldWork work);
    void Update(FieldWork work);
    void Delete(FieldWork work);
}
