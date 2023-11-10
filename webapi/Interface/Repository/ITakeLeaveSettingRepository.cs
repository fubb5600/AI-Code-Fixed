using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface ITakeLeaveSettingRepository
{
    TakeLeaveSetting? GetById(int id);
    IEnumerable<TakeLeaveSetting> GetByCondition(Expression<Func<TakeLeaveSetting, bool>> condition);
    void Add(TakeLeaveSetting setting);
    void Update(TakeLeaveSetting setting);
    void Delete(TakeLeaveSetting ansettingnual);
}
