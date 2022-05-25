using VconClient.Views;
using VthlLibrary.Vcon;

namespace VconClient.Presenters
{
    public class RmqCredentialsPresenter : IRmqCredentialsPresenter
    {

        IRmqCredentialsView _rmqCredentialsView;

        public event EventHandler<RmqParamsAvailableEventArgs> RmqParametersAvailable;

        public RmqCredentialsPresenter(IRmqCredentialsView rmqCredentialsView)
        {
            _rmqCredentialsView = rmqCredentialsView;

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            _rmqCredentialsView.ConnectButtonClicked += (_, _) => RmqParametersAvailable?.Invoke(this, new(_rmqCredentialsView.Hostname,
                                                                                                           _rmqCredentialsView.Username,
                                                                                                           _rmqCredentialsView.Password,
                                                                                                           _rmqCredentialsView.SessionId));
        }

        public void ShowView(string hostname, string username, string password, string sessionid)
        {
            _rmqCredentialsView.ShowUp(hostname, username, password, sessionid);
        }
    }
}
