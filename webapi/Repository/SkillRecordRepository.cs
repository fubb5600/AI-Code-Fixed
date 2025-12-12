using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class SkillRecordRepository: ISkillRecordRepository
{
    private readonly StaffOpsPortalContext _context;

    public SkillRecordRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public SkillRecord? GetById(int id)
    {
        return _context.SkillRecord.Find(id);
    }

    public IEnumerable<SkillRecord> GetByCondition(Expression<Func<SkillRecord, bool>> condition)
    {
        return _context.SkillRecord.Where(condition).ToList();
    }

    public void Add(SkillRecord skill)
    {
        _context.SkillRecord.Add(skill);
        _context.SaveChanges();
    }

    public void Update(SkillRecord skill)
    {
        _context.SkillRecord.Update(skill);
        _context.SaveChanges();
    }

    public void Delete(SkillRecord skill)
    {
        _context.Remove(skill);
        _context.SaveChanges();
    }

    public void Delete(List<SkillRecord> skills)
    {
        _context.RemoveRange(skills);
        _context.SaveChanges();
    }
}
