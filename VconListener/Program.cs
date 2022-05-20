using VconListener.Presteners;

namespace VconListener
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

            IMainPresenter mainPresenter = new MainPresenter();

            Application.Run((MainView)mainPresenter.GetMainView());
        }
    }
}
