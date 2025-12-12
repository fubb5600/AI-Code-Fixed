using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class CertificateRepository: ICertificateRepository
    {
        private readonly StaffOpsPortalContext _context;

        public CertificateRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public Certificate? GetById(int id)
        {
            return _context.Certificate.Find(id);
        }

        public IEnumerable<Certificate> GetByCondition(Expression<Func<Certificate, bool>> condition)
        {
            return _context.Certificate.Where(condition).ToList();
        }

        public void Add(Certificate cert)
        {
            _context.Certificate.Add(cert);
            _context.SaveChanges();
        }

        public void Update(Certificate cert)
        {
            _context.Certificate.Update(cert);
            _context.SaveChanges();
        }

        public void Delete(Certificate cert)
        {
            _context.Remove(cert);
            _context.SaveChanges();
        }

        public void Delete(List<Certificate> certs)
        {
            _context.RemoveRange(certs);
            _context.SaveChanges();
        }
    }
}
