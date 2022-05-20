using VthlLibrary.Vcon;

namespace VconListener.Presteners
{
    public interface IRmqCredentialsPresenter
    {
        event EventHandler<RmqParamsAvailableEventArgs> RmqParametersAvailable;

        void ShowView(string hostname, string username, string password, string listenerId);
    }
}
