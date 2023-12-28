using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IEventCalendarRepository
{
    EventCalendar? GetById(int id);
    IEnumerable<EventCalendar> GetByCondition(Expression<Func<EventCalendar, bool>> condition);
    void Add(EventCalendar eventc);
    void Update(EventCalendar eventc);
    void Delete(EventCalendar eventc);
}
