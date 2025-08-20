using HYS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Core.Abstractions
{
    public interface IMeetingsRepository
    {
        Task<int> CreateMeeting(Meeting meeting);
        Task<int> DeleteMeeting(int id);
        Task<List<Meeting>> GetMeetings();
        Task<List<Meeting>> GetMeetingsForUser(int userId);
        Task<List<Meeting>> GetMeetingsForUsers(List<int> userId);
    }
}
