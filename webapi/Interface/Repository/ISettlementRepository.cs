using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ISettlementRepository
{
    Settlement? GetById(int id);
    IEnumerable<Settlement> GetByCondition(Expression<Func<Settlement, bool>> condition);
    void Add(Settlement set);
    void Update(Settlement set);
    void Delete(Settlement set);
}
