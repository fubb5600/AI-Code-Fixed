using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IPaymentTypeRepository
{
    IEnumerable<PaymentType> GetByCondition(Expression<Func<PaymentType, bool>> condition);
}
