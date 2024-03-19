using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IPersonalInfoRepository
    {
        PersonalInfo? GetById(int id);
        IEnumerable<PersonalInfo> GetByCondition(Expression<Func<PersonalInfo, bool>> condition);
        void Add(PersonalInfo info);
        void Update(PersonalInfo info);
        void Delete(PersonalInfo info);
    }
}
