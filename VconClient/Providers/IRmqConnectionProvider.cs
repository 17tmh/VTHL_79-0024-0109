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
    public interface IRmqConnectionProvider
    {
        string HostName { get; }
        string Password { get; }
        string SessionId { get; }
        string UserName { get; }
        string QueueName { get; }

        event EventHandler<ControlAndStatusResponseEventArgs> ReceivedControlAndStatusResponse;
        event EventHandler<ObjectResponseEventArgs> ReceivedObjectResponse;
        event EventHandler<SubscribeResponseEventArgs> ReceivedSubscribeResponse;
        event EventHandler<SubscriptionDataAsyncEventArgs> ReceivedSubscriptionDataAsync;
        event EventHandler<UnsubscribeResponseEventArgs> ReceivedUnsubscribeResponse;

        event EventHandler<MessageSentEventArgs> SentMessage;

        event EventHandler<BasicReturnEventArgs> BasicReturnEvent;

        event EventHandler<ShutdownEventArgs> ShutdownEvent;

        void SetParameters(string hostname, string username, string password, string sessionid);

        void Connect();
        void Disconnect();
        void Send(string message);
    }
}
