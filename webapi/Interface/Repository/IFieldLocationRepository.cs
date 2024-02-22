using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IFieldLocationRepository
{
    FieldLocation? GetById(int id);
    IEnumerable<FieldLocation> GetByCondition(Expression<Func<FieldLocation, bool>> condition);
    void Add(FieldLocation location);
    void Update(FieldLocation location);
    void Delete(FieldLocation location);
}
