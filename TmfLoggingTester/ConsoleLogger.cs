using Interfaces;

namespace TmfLoggingTester
{
    public class ConsoleLogger : TiEventLogger
    {
        public void SendException(Exception ex)
        {
            throw ex;
        }

        public void WriteEntry(string message, EventLogLevel level)
        {
            Console.WriteLine($"Event WriteEntry: {message}");
            Console.WriteLine($"Event Level: {level.ToString()}");
        }
    }
}
