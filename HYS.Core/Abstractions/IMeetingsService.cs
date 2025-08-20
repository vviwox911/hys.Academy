using HYS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Core.Abstractions
{
    public interface IMeetingsService
    {
        Task<int> CreateMeeting(Meeting meeting);
        Task<int> DeleteMeeting(int id);
        Task<List<Meeting>> GetMetings();
        Task<List<Meeting>> GetMeetingsForUser(int userId);
        Task<List<Meeting>> GetMeetingsForUsers(List<int> userIds);
        int NumberOfMeetings();

    }
}
