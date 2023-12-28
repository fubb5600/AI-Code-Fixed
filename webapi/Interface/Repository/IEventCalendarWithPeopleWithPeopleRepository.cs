using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IEventCalendarWithPeopleRepository
{
    EventCalendarWithPeople? GetById(int id);
    IEnumerable<EventCalendarWithPeople> GetByCondition(Expression<Func<EventCalendarWithPeople, bool>> condition);
    void Add(EventCalendarWithPeople people);
    void AddRange(List<EventCalendarWithPeople> people);
    void Update(EventCalendarWithPeople people);
    void Delete(EventCalendarWithPeople people);
}
