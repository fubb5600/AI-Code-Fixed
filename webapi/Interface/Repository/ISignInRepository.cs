using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface ISignInRepository
    {
        SignIn? GetById(int id);
        IEnumerable<SignIn> GetByCondition(Expression<Func<SignIn, bool>> condition);
        void Add(SignIn signIn);
        void Update(SignIn signIn);
        void Delete(SignIn signIn);
    }
}
