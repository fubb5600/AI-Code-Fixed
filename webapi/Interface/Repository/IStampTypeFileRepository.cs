using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IStampTypeFileRepository
{
    StampTypeFile? GetById(int id);
    IEnumerable<StampTypeFile> GetByCondition(Expression<Func<StampTypeFile, bool>> condition);
    void Add(StampTypeFile file);
    void Delete(StampTypeFile file);
}
