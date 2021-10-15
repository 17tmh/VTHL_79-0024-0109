using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VconClient.Presenters
{
    public interface IRmqCredentialsPresenter
    {
        event EventHandler<RmqParamsAvailableEventArgs> RmqConnectionParametersAvailable;
        void ShowView(string hostname, string username, string password, string sessionid);
    }
}
