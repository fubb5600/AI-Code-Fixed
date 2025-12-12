using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class AnnualLeaveRepository: IAnnualLeaveRepository
    {
        private readonly StaffOpsPortalContext _context;

        public AnnualLeaveRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public AnnualLeave? GetById(int id)
        {
            return _context.AnnualLeave.Find(id);
        }

        public IEnumerable<AnnualLeave> GetByCondition(Expression<Func<AnnualLeave, bool>> condition)
        {
            return _context.AnnualLeave.Where(condition).Include(user => user.UserInfo).ToList();
        }

        public void Add(AnnualLeave annualLeave)
        {
            _context.AnnualLeave.Add(annualLeave);
            _context.SaveChanges();
        }

        public void Update(AnnualLeave annualLeave)
        {
            _context.AnnualLeave.Update(annualLeave);
            _context.SaveChanges();
        }

        public void Update(List<AnnualLeave> annualLeaves)
        {
            _context.AnnualLeave.UpdateRange(annualLeaves);
            _context.SaveChanges();
        }

        public void Delete(AnnualLeave annualLeave)
        {
            _context.Remove(annualLeave);
            _context.SaveChanges();
        }
    }
}
