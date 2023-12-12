using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IAnnouncePublishFileRepository
{
    AnnouncePublishFile? GetById(int id);
    IEnumerable<AnnouncePublishFile> GetByCondition(Expression<Func<AnnouncePublishFile, bool>> condition);
    void Add(AnnouncePublishFile file);
    void Delete(AnnouncePublishFile file);
}
