using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class InvoiceRepository: IInvoiceRepository
    {
        private readonly StaffOpsPortalContext _context;

        public InvoiceRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public Invoice? GetById(int id)
        {
            return _context.Invoice.Find(id);
        }

        public IEnumerable<Invoice> GetByCondition(Expression<Func<Invoice, bool>> condition)
        {
            return _context.Invoice
                .Where(condition).ToList();
        }

        public void Add(Invoice invoice)
        {
            _context.Invoice.Add(invoice);
            _context.SaveChanges();
        }

        public void Update(Invoice invoice)
        {
            _context.Invoice.Update(invoice);
            _context.SaveChanges();
        }

        public void Delete(Invoice invoice)
        {
            _context.Remove(invoice);
            _context.SaveChanges();
        }
    }
}
