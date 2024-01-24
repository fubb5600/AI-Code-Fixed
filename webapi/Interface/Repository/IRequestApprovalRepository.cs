using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IRequestApprovalRepository
    {
        RequestApproval? GetById(int id);
        IEnumerable<RequestApproval> GetByCondition(Expression<Func<RequestApproval, bool>> condition);
        void Add(RequestApproval request);
        void Update(RequestApproval request);
        void Delete(RequestApproval request);
    }
}
