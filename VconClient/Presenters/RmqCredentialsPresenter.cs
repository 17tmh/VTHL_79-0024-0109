using System;
using VconClient.Views;

namespace VconClient.Presenters
{
    public class RmqCredentialsPresenter: IRmqCredentialsPresenter
    {

        IRmqCredentialsView _rmqCredentialsView;

        public event EventHandler<ConnectEventArgs> RmqConnectionParametersAvailable;

        public RmqCredentialsPresenter(IRmqCredentialsView rmqCredentialsView)
        {
            _rmqCredentialsView = rmqCredentialsView;

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            _rmqCredentialsView.ConnectButtonClicked += (sender, e) => RmqConnectionParametersAvailable?.Invoke(this, e);
        }

        public void ShowView(string hostname, string username, string password, string virtualhost, string exchangename, string sessionid)
        {
            _rmqCredentialsView.ShowUp(hostname, username, password, virtualhost, exchangename, sessionid);
        }




    }
}
