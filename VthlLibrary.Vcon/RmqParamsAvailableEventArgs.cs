using System;

namespace VthlLibrary.Vcon
{
    public class RmqParamsAvailableEventArgs : EventArgs
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string SessionOrListenerId { get; private set; }

        public RmqParamsAvailableEventArgs(string hostName, string userName, string password, string sessionOrListenerId)
        {
            HostName = hostName;
            UserName = userName;
            Password = password;
            SessionOrListenerId = sessionOrListenerId;
        }
    }
}
