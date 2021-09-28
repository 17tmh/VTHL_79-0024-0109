using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VconClient.Presenters
{
    public interface IRmqCredentialsPresenter
    {
        event EventHandler<ConnectEventArgs> RmqConnectionParametersAvailable;
        public void ShowView(string hostname, string username, string password, string virtualhost, string exchangename, string sessionid);
    }
}
