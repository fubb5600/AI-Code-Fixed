using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository
{
    public interface ISkillRecordRepository
    {
        SkillRecord? GetById(int id);
        IEnumerable<SkillRecord> GetByCondition(Expression<Func<SkillRecord, bool>> condition);
        void Add(SkillRecord skill);
        void Update(SkillRecord skill);
        void Delete(SkillRecord skill);
        void Delete(List<SkillRecord> skills);
    }
}
