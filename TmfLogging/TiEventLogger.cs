
namespace Interfaces
{
    public enum EventLogLevel
        {
            Error,
            Warning,
            Information
        }

    public interface TiEventLogger
    {
        void WriteEntry(string message, EventLogLevel level);

        void SendException(System.Exception ex);
    }
}
