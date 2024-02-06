using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IFeeApplyRepository
{
    FeeApply? GetById(int id);
    IEnumerable<FeeApply> GetByCondition(Expression<Func<FeeApply, bool>> condition);
    void Add(FeeApply fee);
    void Update(FeeApply fee);
    void Delete(FeeApply fee);
}
