using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IAnnouncePublishRepository
{
    AnnouncePublish? GetById(int id);
    IEnumerable<AnnouncePublish> GetByCondition(Expression<Func<AnnouncePublish, bool>> condition);
    void Add(AnnouncePublish annex);
    void Update(AnnouncePublish annex);
    void Delete(AnnouncePublish annex);
}
