using HYS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Core.Abstractions
{
    public interface IMeetingSchedulerRepository
    {
        Task<Meeting?> ScheduleMeeting(
             int id,
             List<int> participantIds,
             int durationMinutes,
             DateTime earliestStart,
             DateTime latestEnd);
    }
}
