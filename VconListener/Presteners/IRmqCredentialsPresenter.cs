using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon;

namespace VconListener.Presteners
{
    public interface IRmqCredentialsPresenter
    {
        event EventHandler<RmqParamsAvailableEventArgs> RmqParametersAvailable;

        void ShowView(string hostname, string username, string password, string listenerId);
    }
}
