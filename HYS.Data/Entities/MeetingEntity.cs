using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Data.Entities
{
    public class MeetingEntity
    {
        public int Id { get; set; }
        public List<int> ParticipantIds { get; set; } = new List<int>();
        public DateTime StartTime { get; set; } 
        public DateTime EndTime { get; set; }
    }
}
