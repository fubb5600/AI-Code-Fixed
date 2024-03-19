using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class PersonalInfoRepository: IPersonalInfoRepository
    {
        private readonly StaffOpsPortalContext _context;

        public PersonalInfoRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public PersonalInfo? GetById(int id)
        {
            return _context.PersonalInfo.Find(id);
        }

        public IEnumerable<PersonalInfo> GetByCondition(Expression<Func<PersonalInfo, bool>> condition)
        {
            return _context.PersonalInfo
                .Include(user => user.UserInfo)
                .ThenInclude(group => group!.Group)
                .Include(work => work.WorkExperience)
                .Include(family => family.FamilyBackground)
                .Include(achieve => achieve.AchievementExperience)
                .Include(skill => skill.SkillRecord)
                .Include(crt => crt.Certificate)
                .Where(condition).ToList();
        }

        public void Add(PersonalInfo info)
        {
            _context.PersonalInfo.Add(info);
            _context.SaveChanges();
        }

        public void Update(PersonalInfo info)
        {
            _context.PersonalInfo.Update(info);
            _context.SaveChanges();
        }

        public void Delete(PersonalInfo info)
        {
            _context.Remove(info);
            _context.SaveChanges();
        }
    }
}
