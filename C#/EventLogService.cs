using System.Diagnostics;

namespace TollFeeCalculator
{
    public interface IEventLogService
    {
        void Write(string message, EventLogEntryType entryType);
    }

    public class EventLogService : IEventLogService
    {
        private readonly string _sourceName;
        private readonly string _logName;

        public EventLogService(string sourceName, string logName)
        {
            _sourceName = sourceName;
            _logName = logName;
        }

        public void Write(string message, EventLogEntryType entryType)
        {
            if (!OperatingSystem.IsWindows())
            {
                return;
            }

            try
            {
                EventLog.WriteEntry(_sourceName, message, entryType);
            }
            catch
            {
                // Ignore event log write failures to avoid crashing the API.
            }
        }
    }
}
