using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IAnnualLeaveRepository
{
    AnnualLeave? GetById(int id);
    IEnumerable<AnnualLeave> GetByCondition(Expression<Func<AnnualLeave, bool>> condition);
    void Add(AnnualLeave annualLeave);
    void Update(AnnualLeave annualLeave);
    void Update(List<AnnualLeave> annualLeave);
    void Delete(AnnualLeave annualLeave);
}

