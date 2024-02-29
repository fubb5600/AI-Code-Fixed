using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IStampTypeRepository
    {
        StampType? GetById(int id);
        IEnumerable<StampType> GetByCondition(Expression<Func<StampType, bool>> condition);
        void Add(StampType stamp);
        void Update(StampType stamp);
        void Delete(StampType stamp);
    }
}
