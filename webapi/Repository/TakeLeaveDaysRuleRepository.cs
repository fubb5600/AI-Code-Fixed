using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class TakeLeaveDaysRuleRepository: ITakeLeaveDaysRuleRepository
    {
        private readonly StaffOpsPortalContext _context;

        public TakeLeaveDaysRuleRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public TakeLeaveDaysRule? GetById(int id)
        {
            return _context.TakeLeaveDaysRule.Find(id);
        }

        public IEnumerable<TakeLeaveDaysRule> GetByCondition(Expression<Func<TakeLeaveDaysRule, bool>> condition)
        {
            return _context.TakeLeaveDaysRule
                .Include(type => type.TakeLeaveType)
                .Where(condition).ToList();
        }

        public void Add(TakeLeaveDaysRule rule)
        {
            _context.TakeLeaveDaysRule.Add(rule);
            _context.SaveChanges();
        }

        public void Update(TakeLeaveDaysRule rule)
        {
            _context.TakeLeaveDaysRule.Update(rule);
            _context.SaveChanges();
        }

        public void Delete(TakeLeaveDaysRule rule)
        {
            _context.Remove(rule);
            _context.SaveChanges();
        }
    }
}
