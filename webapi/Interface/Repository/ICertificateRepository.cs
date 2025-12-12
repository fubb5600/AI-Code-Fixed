using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ICertificateRepository
{
    Certificate? GetById(int id);
    IEnumerable<Certificate> GetByCondition(Expression<Func<Certificate, bool>> condition);
    void Add(Certificate cert);
    void Update(Certificate cert);
    void Delete(Certificate cert);

    void Delete(List<Certificate> certs);
}
