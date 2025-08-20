using HYS.API.Contracts;
using HYS.Core.Abstractions;
using HYS.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HYS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingsController : ControllerBase
    {
        private readonly IMeetingSchedulerService _schedulerService;
        private readonly IMeetingsService _meetingsService;

        public MeetingsController(IMeetingSchedulerService schedulerService, IMeetingsService meetingsService)
        {
            _schedulerService = schedulerService;
            _meetingsService = meetingsService;
        }

        [HttpPost("schedule")]
        public async Task<ActionResult> Scedule([FromBody] ScheduleRequest request)
        {
            var meeting = await _schedulerService.ScheduleMeeting(
                _meetingsService.NumberOfMeetings() + 1,
                request.ParticipantIds,
                request.DurationMinutes,
                request.EarliestStart,
                request.LatestEnd);
            if (meeting == null)
                return BadRequest("Не удалось найти доступный слот либо слишком мало участников");

            return Ok(meeting);
        }
        [HttpGet("allmeetings")]
        public async Task<ActionResult<List<ScheduleRespoce>>> GetMeetings()
        {
            var meetings = await _meetingsService.GetMetings();

            var responce = meetings.Select(m => new ScheduleRespoce(m.Id, m.ParticipantIds, m.StartTime, m.EndTime));

            return Ok(responce);
        }
    }
}
