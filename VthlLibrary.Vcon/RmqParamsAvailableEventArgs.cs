using System;

namespace VthlLibrary.Vcon
{
    public class RmqParamsAvailableEventArgs : EventArgs
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string SessionId { get; private set; }

        public RmqParamsAvailableEventArgs(string hostName, string userName, string password, string sessionId)
        {
            HostName = hostName;
            UserName = userName;
            Password = password;
            SessionId = sessionId;
        }
    }
}
