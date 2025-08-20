using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Core.Models
{
    public class Meeting
    {
        public const int MIN_MEETING_PARTICIPANTS = 2;

        private Meeting(int id, List<int> participantIds, DateTime startTime, DateTime endTime)
        {
            Id = id;
            ParticipantIds = participantIds;
            StartTime = startTime;
            EndTime = endTime;
        }

        public int Id { get; }
        public List<int> ParticipantIds { get; }
        public DateTime StartTime { get; }
        public DateTime EndTime { get; }

        public static (Meeting Meeting, string Error) Create(int id, List<int> participantsIds, DateTime startTime, DateTime endTime)
        {
            var error = string.Empty;

            if (participantsIds == null || participantsIds.Count < MIN_MEETING_PARTICIPANTS)
                error = $"At least {MIN_MEETING_PARTICIPANTS} participants are required for a meeting";
            if (startTime >= endTime)
                error = "StartTime must be earlier than EndTime";

            var meeting = new Meeting(id, participantsIds, startTime, endTime);

            return (meeting, error);
        }
    }
}
