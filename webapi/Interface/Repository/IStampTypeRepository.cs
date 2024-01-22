using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IStampTypeRepository
    {
        IEnumerable<StampType> GetByCondition(Expression<Func<StampType, bool>> condition);
    }
}
