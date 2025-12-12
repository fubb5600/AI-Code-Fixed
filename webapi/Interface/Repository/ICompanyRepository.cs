using System.Linq.Expressions;

namespace webapi.Interface.Repository
{
    public interface ICompanyRepository
    {
        Models.Company? GetById(int id);
        IEnumerable<Models.Company> GetByCondition(Expression<Func<Models.Company, bool>> condition);
    }
}
