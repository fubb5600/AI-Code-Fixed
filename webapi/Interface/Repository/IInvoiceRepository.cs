using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IInvoiceRepository
{
    Invoice? GetById(int id);
    IEnumerable<Invoice> GetByCondition(Expression<Func<Invoice, bool>> condition);
    void Add(Invoice invoice);
    void Update(Invoice invoice);
    void Delete(Invoice invoice);
}
