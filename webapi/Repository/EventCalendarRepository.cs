using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class EventCalendarRepository: IEventCalendarRepository
{
    private readonly StaffOpsPortalContext _context;

    public EventCalendarRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public EventCalendar? GetById(int id)
    {
        return _context.EventCalendar.Find(id);
    }

    public IEnumerable<EventCalendar> GetByCondition(Expression<Func<EventCalendar, bool>> condition)
    {
        IQueryable<EventCalendar> result = _context.EventCalendar
            .Include(user => user.EventCalendarWithPeople);

        return result.Where(condition).ToList();
    }

    public void Add(EventCalendar eventc)
    {
        _context.EventCalendar.Add(eventc);
        _context.SaveChanges();
    }

    public void Update(EventCalendar eventc)
    {
        _context.EventCalendar.Update(eventc);
        _context.SaveChanges();
    }

    public void Delete(EventCalendar eventc)
    {
        _context.Remove(eventc);
        _context.SaveChanges();
    }
}
