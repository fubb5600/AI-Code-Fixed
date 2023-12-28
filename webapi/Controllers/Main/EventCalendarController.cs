using AutoMapper;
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
    /// <returns>查詢結果</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<EventViewModel>), 200)]
    public IActionResult Get()
    {
        Expression<Func<EventCalendar, bool>> condition = item => item.StartDate.Month == DateTime.Now.Month;

        var eventCalendar = _eventCalendarRepository.GetByCondition(condition);

        var query = from calendar in eventCalendar
                    select new EventViewModel
                    {
                        id = calendar.Id,
                        title = calendar.EventName,
                        start = calendar.StartDate,
                        end = calendar.EndDate,
                        startStr = calendar.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                        endStr = calendar.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                        allDay = calendar.AllDay,
                        backgroundColor = calendar.Color,
                        extendedProps  = new ExtendedPropsViewModel
                        {
                            startTime = calendar.StartDate.ToString("HH:mm"),
                            endTime = calendar.EndDate.ToString("HH:mm"),
                            color = calendar.Color,
                            content = calendar.Description,
                            location = calendar.Location,
                            user = calendar.EventCalendarWithPeople.ToList()
                        }
                    };

        query = query.ToList();

        return Ok(query ?? Enumerable.Empty<EventViewModel>());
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

                return StatusCode(201);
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
                EventCalendar eventCalendar = _mapper.Map<EventCalendar>(request);

                _eventCalendarRepository.Update(eventCalendar);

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
    /// <param name="Id">行事曆Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(int Id)
    {
        var eventCalendar = _eventCalendarRepository.GetById(Id);

        if (eventCalendar == null)
        {
            return NotFound("沒有該筆資料");
        }

        _eventCalendarRepository.Delete(eventCalendar);

        var eventCalendarWithPeople = _eventCalendarWithPeopleRepository.GetByCondition(item => item.EventCalendarId == Id);

        foreach (var item in eventCalendarWithPeople)
        {
            _eventCalendarWithPeopleRepository.Delete(item);
        }       

        return Ok("刪除成功");
    }
}
