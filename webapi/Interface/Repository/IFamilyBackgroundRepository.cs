using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IFamilyBackgroundRepository
    {
        FamilyBackground? GetById(int id);
        IEnumerable<FamilyBackground> GetByCondition(Expression<Func<FamilyBackground, bool>> condition);
        void Add(FamilyBackground family);
        void Update(FamilyBackground family);
        void Delete(FamilyBackground family);
        void Delete(List<FamilyBackground> familys);
    }
}
