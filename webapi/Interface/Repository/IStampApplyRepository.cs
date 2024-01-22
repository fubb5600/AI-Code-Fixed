using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IStampApplyRepository
{
    StampApply? GetById(int id);
    IEnumerable<StampApply> GetByCondition(Expression<Func<StampApply, bool>> condition);
    void Add(StampApply StampApply);
    void Update(StampApply StampApply);
    void Delete(StampApply StampApply);
}
