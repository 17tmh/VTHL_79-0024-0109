using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VconClient
{
    public class ConnectEventArgs : EventArgs
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string SessionId { get; private set; }

        public ConnectEventArgs(string hostName, string userName, string password, string sessionId)
        {
            HostName = hostName;
            UserName = userName;
            Password = password;
            SessionId = sessionId;
        }
    }
}
