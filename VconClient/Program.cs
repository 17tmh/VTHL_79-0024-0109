using Autofac;
using VconClient.Presenters;
using VconClient.Views;

namespace VconClient
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var container = ContainerConfig.Configure();

            using (var scope = container.BeginLifetimeScope())
            {
                var mainPresenter = scope.Resolve<IMainPresenter>();
                IMainView mainView = mainPresenter.GetMainView();
                Application.Run((MainView)mainView);
            }
        }
    }
}
