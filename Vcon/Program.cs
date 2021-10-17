using System;
using System.Threading;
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

            var container = ContainerConfig.Configure();

            try
            {
                using (var scope = container.BeginLifetimeScope())
                using (var vconApp = scope.Resolve<IVconApp>())
                {
                    try
                    {
                        vconApp.Init();
                        vconApp.Run();
                    }
                    catch (Exception ex)
                    {
                        Log.Error("VCON: Ending with Exception!");
                        Log.Error(ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("VCON: Ending with Exception in constructor!");
                Log.Error(ex.ToString());
            }

            Thread.Sleep(500); // Wait for async logging
            Environment.Exit(0);
        }
    }
}
