using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace VconListener.Presteners
{
    public class MainPresenter : IMainPresenter
    {
        private IMainView _mainView;

        public MainPresenter()
        {
            _mainView = new MainView();

            PrintWelcomeMessage();
        }

        public IMainView GetMainView()
        {
            return _mainView;
        }

        private void PrintWelcomeMessage()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Welcome to {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product}.");
            sb.AppendLine("");
            sb.AppendLine("Click button \"Info\" to get further information.");
            sb.AppendLine("Click button \"Connect\" to connect with VCON.");
            sb.AppendLine("");
            sb.AppendLine("###################################");

            _mainView.StatusTextBoxAppend(sb.ToString());
        }
    }
}
