using HYS.Core.Abstractions;
using HYS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Service.Services
{
    public class MeetingsService : IMeetingsService
    {
        private readonly IMeetingsRepository _meetingRepository;
        public MeetingsService(IMeetingsRepository meetingRepository)
        {
            _meetingRepository = meetingRepository;
        }

        public async Task<int> CreateMeeting(Meeting meeting)
        {
            return await _meetingRepository.CreateMeeting(meeting);
        }

        public async Task<int> DeleteMeeting(int id)
        {
            return await _meetingRepository.DeleteMeeting(id);
        }

        //public async Task<List<Meeting>> GetMeetings()
        //    {
        //        return await _meetingRepository.GetMeetings();
        //    }

        public async Task<List<Meeting>> GetMeetingsForUser(int userId)
        {
            return await _meetingRepository.GetMeetingsForUser(userId);
        }

        public async Task<List<Meeting>> GetMeetingsForUsers(List<int> userIds)
        { 
            return await _meetingRepository.GetMeetingsForUsers(userIds);
        }

        public async Task<List<Meeting>> GetMetings()
        {
            return await _meetingRepository.GetMeetings();
        }

        public int NumberOfMeetings()
        {
            return _meetingRepository.GetMeetings().Result.Count;
        }
    }
}
