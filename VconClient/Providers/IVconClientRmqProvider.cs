using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;

namespace VconClient.Providers
{
    public interface IVconClientRmqProvider
    {
        string HostName { get; }
        string UserName { get; }
        string Password { get; }
        string SessionId { get; }
        
        string QueueName { get; }

        event EventHandler<VconMessageEventArgs> VconMessageReceived;
        event EventHandler<VconMessageSentEventArgs> VconMessageSent;
        event EventHandler<VconMessageEventArgs> NoRouteEvent;
        event EventHandler<ShutdownEventArgs> ShutdownEvent;
        event EventHandler<CallbackExceptionEventArgs> ChannelOrConnectionException;

        void Connect(string hostname, string username, string password, string sessionid);
        void Disconnect();
        void Send(string json);
    }
}
