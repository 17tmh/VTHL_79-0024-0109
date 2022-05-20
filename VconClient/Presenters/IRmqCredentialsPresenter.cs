using VthlLibrary.Vcon;

namespace VconClient.Presenters
{
    public interface IRmqCredentialsPresenter
    {
        event EventHandler<RmqParamsAvailableEventArgs> RmqParametersAvailable;

        void ShowView(string hostname, string username, string password, string sessionid);
    }
}
