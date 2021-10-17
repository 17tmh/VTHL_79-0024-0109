using System;
using VconClient.Views;
using VthlLibrary.Vcon;

namespace VconListener.Presteners
{
    public class RmqCredentialsPresenter: IRmqCredentialsPresenter
    {

        IRmqCredentialsView _rmqCredentialsView;

        public event EventHandler<RmqParamsAvailableEventArgs> RmqParametersAvailable;

        public RmqCredentialsPresenter()
        {
            _rmqCredentialsView = new RmqCredentialsView();

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            _rmqCredentialsView.ConnectButtonClicked += (sender, ea) => RmqParametersAvailable?.Invoke(sender, ea);
        }

        public void ShowView(string hostname, string username, string password, string sessionid)
        {
            _rmqCredentialsView.ShowUp(hostname, username, password, sessionid);
        }
    }
}
