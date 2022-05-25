namespace VconClient.Views
{
    public interface IRmqCredentialsView
    {
        string Hostname { get; }
        string Username { get; }
        string Password { get; }
        string SessionId { get; }

        event EventHandler ConnectButtonClicked;
        void ShowUp(string hostname, string username, string password, string sessionid);
    }
}
