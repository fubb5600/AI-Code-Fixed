using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IFeeApplyApprovalRepository
    {
        FeeApplyApproval? GetById(int id);
        IEnumerable<FeeApplyApproval> GetByCondition(Expression<Func<FeeApplyApproval, bool>> condition);
        void Add(FeeApplyApproval fee);
        void Update(FeeApplyApproval fee);
        void Delete(FeeApplyApproval fee);
    }
}
