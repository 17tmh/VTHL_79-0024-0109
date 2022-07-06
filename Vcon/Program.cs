using Autofac;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace Vcon
{
    class Program
    {
        static void Main(string[] args)
        {
            // Async Logger
            // No styling with: Console(theme: AnsiConsoleTheme.Code)
            Log.Logger = new LoggerConfiguration().WriteTo.Async(
                a => a.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                               theme: AnsiConsoleTheme.Code)
                ).CreateLogger();

            // Sync Logger
            //Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger(); // Sync Logger

            try
            {
                using var container = ContainerConfig.Configure();
                using var scope = container.BeginLifetimeScope();
                using var vconApp = scope.Resolve<IVconApp>();

                if (args.Length == 0)
                    throw new Exception("Missing parameter: Path for storing TMF files.");
                if (args.Length > 1)
                    throw new Exception("Too many parameters.");

                vconApp.Init(args[0]);
                vconApp.Run();
            }
            catch (Exception ex)
            {
                Log.Error($"VCON: Ending with Exception!");
                Log.Error($"VCON: {ex.Message}");
                Thread.Sleep(500); // Wait for async logging
            }
        }
    }
}
