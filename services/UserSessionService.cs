using System.Collections.Generic;

namespace EventEaseApp.Services
{
    public class UserSessionService
    {
        public string UserName { get; set; } = "";
        public bool IsLoggedIn { get; set; } = false;
        
        // Advanced: Track attended events with a session-wide list
        public List<string> AttendedEvents { get; private set; } = new();

        public void AddAttendance(string eventName)
        {
            if (!AttendedEvents.Contains(eventName))
            {
                AttendedEvents.Add(eventName);
            }
        }

        public int GetAttendanceCount() => AttendedEvents.Count;
    }
}