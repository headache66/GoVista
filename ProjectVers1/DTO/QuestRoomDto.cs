using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectVers1.DTO
{
    public class QuestRoomDto
    {
        public int EventId { get; set; }
        public string EventName { get; set; }
        public int EventPrice { get; set; }
        public int PlaceId { get; set; }
        public DateTime EventDate { get; set; }
        public string EventDescription { get; set; }
        public string EventImage { get; set; }
        public int QRAgeMin { get; set; }
        public int QRAgeMax { get; set; }
        public bool Available { get; set; }
    }
}