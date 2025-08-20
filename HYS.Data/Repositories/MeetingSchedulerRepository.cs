using HYS.Core.Abstractions;
using HYS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Data.Repositories
{
    public class MeetingSchedulerRepository : IMeetingSchedulerRepository
    {
        private readonly IMeetingsRepository _meetingsRepository;

        private static readonly TimeSpan WorkDayStart = new(9,0,0);
        private static readonly TimeSpan WorkDayEnd = new(17,0,0);

        private const int BUFFER_MINS = 15;

        public MeetingSchedulerRepository(IMeetingsRepository meetingsRepository)
        {
            _meetingsRepository = meetingsRepository;
        }

        public async Task<Meeting?> ScheduleMeeting(
            int id,
           List<int> participantIds,
            int durationMinutes,
            DateTime earliestStart,
            DateTime latestEnd)
        {
            if(participantIds == null || participantIds.Count < Meeting.MIN_MEETING_PARTICIPANTS)
                return null;

            var allMeetings = await _meetingsRepository.GetMeetingsForUsers(participantIds);

            var dayStart = earliestStart.Date.Add(WorkDayStart);
            var dayEnd = earliestStart.Date.Add(WorkDayEnd);

            var current = earliestStart;

            while (current.AddMinutes(durationMinutes) <= latestEnd) 
            {
                var slotEnd = current.AddMinutes(durationMinutes);

                bool overlap = allMeetings.Any(m =>
                    current < m.EndTime.AddMinutes(BUFFER_MINS) &&
                    slotEnd.AddMinutes(BUFFER_MINS) > m.StartTime);

                if (!overlap)
                {
                    var (meeting, error) = Meeting.Create(id, participantIds, current, slotEnd);
                    if(!string.IsNullOrEmpty(error))
                        throw new ArgumentException(error);

                    await _meetingsRepository.CreateMeeting(meeting);
                    return meeting;
                }
                current = current.AddMinutes(BUFFER_MINS);
            }
            return null;
        }
    }
}
