using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class EventCalendarController : ControllerBase
{
    private readonly IEventCalendarRepository _eventCalendarRepository;
    private readonly IEventCalendarWithPeopleRepository _eventCalendarWithPeopleRepository;
    private readonly IMapper _mapper;

    public EventCalendarController(IEventCalendarRepository eventCalendarRepository, IEventCalendarWithPeopleRepository eventCalendarWithPeopleRepository, IMapper mapper)
    {
        _eventCalendarRepository = eventCalendarRepository;
        _eventCalendarWithPeopleRepository = eventCalendarWithPeopleRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 行事曆
    /// </summary>
    /// <param name="startTime">關鍵字</param> 
    /// <param name="endTime">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<EventViewModel>), 200)]
    public IActionResult Get([FromQuery] EventCalendarQueryViewModel query)
    {
        Expression<Func<EventCalendar, bool>> condition = item => true;

        if (query.StartTime.HasValue)
        {
            condition = condition.And(item => item.StartDate >= query.StartTime.Value);
        }
        else
        {
            condition = item => item.StartDate.Month == DateTime.Now.Month;
        }
        if (query.EndTime.HasValue)
        {
            condition = condition.And(item => item.EndDate < query.EndTime.Value.AddDays(1));
        }

        var eventCalendar = _eventCalendarRepository.GetByCondition(condition);

        var eventList = from calendar in eventCalendar
                        select new EventViewModel
                        {
                            id = calendar.Id,
                            title = calendar.EventName,
                            start = calendar.StartDate,
                            end = calendar.EndDate,
                            //startStr = calendar.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                            //endStr = calendar.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                            allDay = calendar.AllDay,
                            backgroundColor = calendar.Color,
                            extendedProps = new ExtendedPropsViewModel
                            {
                                startTime = calendar.StartDate.ToString("HH:mm"),
                                endTime = calendar.EndDate.ToString("HH:mm"),
                                color = calendar.Color,
                                content = calendar.Description,
                                location = calendar.Location,
                                user = calendar.EventCalendarWithPeople!.ToList()
                            }
                        };

        eventList = eventList.ToList();

        return Ok(eventList ?? Enumerable.Empty<EventViewModel>());
    }

    /// <summary>
    /// 新增 行事曆
    /// </summary>
    /// <param name="request">行事曆模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] EventCalendarViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                EventCalendar eventCalendar = _mapper.Map<EventCalendar>(request);

                _eventCalendarRepository.Add(eventCalendar);

                var eventCalendarWithPeopleList = new List<EventCalendarWithPeople>();

                foreach (var item in request.UserInfoId)
                {
                    var eventCalendarWithPeople = new EventCalendarWithPeople
                    {
                        UserInfoId = item,
                        EventCalendarId = eventCalendar.Id
                    };

                    eventCalendarWithPeopleList.Add(eventCalendarWithPeople);
                }

                _eventCalendarWithPeopleRepository.AddRange(eventCalendarWithPeopleList);

                return StatusCode(201, "新增成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 行事曆
    /// </summary>
    /// <param name="request">行事曆模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] EventCalendarViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var eventCalendar = _eventCalendarRepository.GetById(request.Id);

                if (eventCalendar == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var eventList = _mapper.Map<EventCalendar>(request);

                eventCalendar.EventName = request.EventName;
                eventCalendar.Description = request.Description;
                eventCalendar.Location = request.Location;
                eventCalendar.AllDay = request.AllDay;
                eventCalendar.Color = request.Color;
                eventCalendar.StartDate = eventList.StartDate;
                eventCalendar.EndDate = eventList.EndDate;

                _eventCalendarRepository.Update(eventCalendar);


                var eventCalendarPeople = _eventCalendarWithPeopleRepository.GetByCondition(item => item.EventCalendarId == eventCalendar.Id);

                foreach (var people in eventCalendarPeople)
                {
                    _eventCalendarWithPeopleRepository.Delete(people);
                }

                var eventCalendarWithPeopleList = new List<EventCalendarWithPeople>();

                foreach (var item in request.UserInfoId)
                {
                    var eventCalendarWithPeople = new EventCalendarWithPeople
                    {
                        UserInfoId = item,
                        EventCalendarId = eventCalendar.Id
                    };

                    eventCalendarWithPeopleList.Add(eventCalendarWithPeople);
                }

                _eventCalendarWithPeopleRepository.AddRange(eventCalendarWithPeopleList);

                return Ok("更新成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 刪除 行事曆
    /// </summary>
    /// <param name="request">行事曆Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var eventCalendar = _eventCalendarRepository.GetById(id);

                if (eventCalendar == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _eventCalendarRepository.Delete(eventCalendar);

                var eventCalendarWithPeople = _eventCalendarWithPeopleRepository.GetByCondition(item => item.EventCalendarId == id);

                foreach (var item in eventCalendarWithPeople)
                {
                    _eventCalendarWithPeopleRepository.Delete(item);
                }
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
