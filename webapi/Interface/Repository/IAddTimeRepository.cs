using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface IAddTimeRepository
    {
        AddTime? GetById(long id);   // ¡ö int ¡÷ long
        IEnumerable<AddTime> GetByCondition(Expression<Func<AddTime, bool>> condition);
        IEnumerable<AddTime> GetAll();
        void Add(AddTime addTime);
        void Update(AddTime addTime);
        void Delete(AddTime addTime);
    }
}
