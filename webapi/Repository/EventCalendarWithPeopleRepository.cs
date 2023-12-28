using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class EventCalendarWithPeopleRepository: IEventCalendarWithPeopleRepository
{
    private readonly StaffOpsPortalContext _context;

    public EventCalendarWithPeopleRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public EventCalendarWithPeople? GetById(int id)
    {
        return _context.EventCalendarWithPeople.Find(id);
    }

    public IEnumerable<EventCalendarWithPeople> GetByCondition(Expression<Func<EventCalendarWithPeople, bool>> condition)
    {
        IQueryable<EventCalendarWithPeople> result = _context.EventCalendarWithPeople
            .Include(user => user.EventCalendar);

        return result.Where(condition).ToList();
    }

    public void Add(EventCalendarWithPeople people)
    {
        _context.EventCalendarWithPeople.Add(people);
        _context.SaveChanges();
    }

    public void AddRange(List<EventCalendarWithPeople> people)
    {
        _context.EventCalendarWithPeople.AddRange(people);
        _context.SaveChanges();
    }

    public void Update(EventCalendarWithPeople people)
    {
        _context.EventCalendarWithPeople.Update(people);
        _context.SaveChanges();
    }

    public void Delete(EventCalendarWithPeople people)
    {
        _context.Remove(people);
        _context.SaveChanges();
    }
}
