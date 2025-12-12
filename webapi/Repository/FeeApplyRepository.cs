using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class FeeApplyRepository: IFeeApplyRepository
    {
        private readonly StaffOpsPortalContext _context;

        public FeeApplyRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public FeeApply? GetById(int id)
        {
            return _context.FeeApply.Find(id);
        }

        public IEnumerable<FeeApply> GetByCondition(Expression<Func<FeeApply, bool>> condition)
        {
            return _context.FeeApply
                .Include(approval => approval.FeeApplyApproval)
                .ThenInclude(app => app!.ProjectManagement)
                .Include(user => user.UserInfo)
                .Include(type => type.PaymentType)
                .Where(condition).ToList();
        }

        public void Add(FeeApply fee)
        {
            _context.FeeApply.Add(fee);
            _context.SaveChanges();
        }

        public void Update(FeeApply fee)
        {
            _context.FeeApply.Update(fee);
            _context.SaveChanges();
        }

        public void Delete(FeeApply fee)
        {
            _context.Remove(fee);
            _context.SaveChanges();
        }
    }
}
