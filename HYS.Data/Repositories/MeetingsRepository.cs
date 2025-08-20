using HYS.Core.Abstractions;
using HYS.Core.Models;
using HYS.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Data.Repositories
{
    public class MeetingsRepository : IMeetingsRepository
    {
        private readonly MeetingDbContext _meetingDbContext;
        public MeetingsRepository(MeetingDbContext context)
        {
            _meetingDbContext = context;
        }


        public async Task<int> CreateMeeting(Meeting meeting)
        {
            var meetingEntity = new MeetingEntity
            {
                ParticipantIds = meeting.ParticipantIds,
                StartTime = meeting.StartTime,
                EndTime = meeting.EndTime
            };
            await _meetingDbContext.Meetings.AddAsync(meetingEntity);
            await _meetingDbContext.SaveChangesAsync();
            return meetingEntity.Id;

        }

        public async Task<int> DeleteMeeting(int id)
        {
            var meeting = await _meetingDbContext.Meetings.FindAsync(id);
            _meetingDbContext.Meetings.Remove(meeting);
            await _meetingDbContext.SaveChangesAsync();

            return id;
        }

        public async Task<List<Meeting>> GetMeetingsForUser(int userId)
        {
            var meetingEntities = await _meetingDbContext.Meetings
                .Where(m => m.ParticipantIds.Contains(userId))
                .ToListAsync();

            var meetings = new List<Meeting>();

            foreach (var entity in meetingEntities)
            {
                var (meeting, error) = Meeting.Create(
                    entity.Id,
                    entity.ParticipantIds,
                    entity.StartTime,
                    entity.EndTime);

                if(string.IsNullOrEmpty(error))
                    meetings.Add(meeting);
                
            }
            return meetings;
        }

        public async Task<List<Meeting>> GetMeetingsForUsers(List<int> userIds)
        {
            var meetings = await _meetingDbContext.Meetings.ToListAsync();

            return meetings
        .Where(m => m.ParticipantIds.Any(p => userIds.Contains(p)))
        .Select(m =>
        {
            var (meeting, error) = Meeting.Create(
                m.Id,
                m.ParticipantIds,
                m.StartTime,
                m.EndTime
            );

            if (!string.IsNullOrEmpty(error))
                throw new InvalidOperationException($"Ошибка создания Meeting: {error}");

            return meeting;
        })
        .ToList();
        }

        public async Task<List<Meeting>> GetMeetings()
        {
            var meetingEntity = await _meetingDbContext.Meetings
                .AsNoTracking()
                .ToListAsync();

            var meetings = meetingEntity
                .Select(u => Meeting.Create(u.Id, u.ParticipantIds, u.StartTime, u.EndTime).Meeting)
                .ToList();

            return meetings;

        }
    }
}
