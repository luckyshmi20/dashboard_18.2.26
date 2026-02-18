using System;
using System.Collections.Generic;
using System.Text;

namespace StudentDashboard.Classes
{
    public class Event
    {
        public int EventID { get; set; }
        public required string EventTitle { get; set; }
        public required string EventDetails { get; set; }
        public DateTime EventDate { get; set; }
        public int UserID { get; set; }
    }
}
