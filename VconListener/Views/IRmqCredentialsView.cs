using VthlLibrary.Vcon;

namespace VconClient.Views
{
    public interface IRmqCredentialsView
    {
        event EventHandler<RmqParamsAvailableEventArgs> ConnectButtonClicked;
        void ShowUp(string hostname, string username, string password, string sessionid);
    }
}
