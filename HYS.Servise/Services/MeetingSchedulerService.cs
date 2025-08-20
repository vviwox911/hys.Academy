using HYS.Core.Abstractions;
using HYS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Service.Services
{
    public class MeetingSchedulerService : IMeetingSchedulerService
    {
        private readonly IMeetingSchedulerRepository _meetingSchedulerRepository;
        public MeetingSchedulerService(IMeetingSchedulerRepository meetingSchedulerRepository)
        {
            _meetingSchedulerRepository = meetingSchedulerRepository;
        }
        public async Task<Meeting?> ScheduleMeeting(int id,List<int> participantIds, int durationMinutes, DateTime earliestStart, DateTime latestEnd)
        {
            return await _meetingSchedulerRepository.ScheduleMeeting(id,participantIds, durationMinutes, earliestStart, latestEnd);
        }
       
    }
}
