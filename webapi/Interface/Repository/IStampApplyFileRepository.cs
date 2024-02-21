using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IStampApplyFileRepository
{
    StampApplyFile? GetById(int id);
    IEnumerable<StampApplyFile> GetByCondition(Expression<Func<StampApplyFile, bool>> condition);
    void Add(StampApplyFile file);
    void Delete(StampApplyFile file);
}
