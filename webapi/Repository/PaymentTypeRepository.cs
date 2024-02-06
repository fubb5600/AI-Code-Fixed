using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class PaymentTypeRepository: IPaymentTypeRepository
{
    private readonly StaffOpsPortalContext _context;

    public PaymentTypeRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }


    public IEnumerable<PaymentType> GetByCondition(Expression<Func<PaymentType, bool>> condition)
    {
        IQueryable<PaymentType> result = _context.PaymentType;

        return result.Where(condition).ToList();
    }
}
