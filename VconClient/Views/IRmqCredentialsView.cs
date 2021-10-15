using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VconClient.Views
{
    public interface IRmqCredentialsView
    {
        event EventHandler<ConParamsAvailableEventArgs> ConnectButtonClicked;
        void ShowUp(string hostname, string username, string password, string sessionid);
    }
}
