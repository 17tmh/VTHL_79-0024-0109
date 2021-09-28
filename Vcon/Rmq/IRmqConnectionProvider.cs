using RabbitMQ.Client.Events;
using System;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;


namespace Vcon.Rmq
{
    public interface IRmqConnectionProvider: IDisposable
    {
        string ExchangeName { get; }
        string HostName { get; }
        string Password { get; }
        string UserName { get; }
        string Vhost { get; }

        event EventHandler<BasicDeliverEventArgs> ReceivedControl;
        event EventHandler<BasicDeliverEventArgs> ReceivedDirectRequest;
        event EventHandler<BasicDeliverEventArgs> ReceivedSubscribeRequest;
        event EventHandler<BasicDeliverEventArgs> ReceivedUnsubscribeRequest;

        event EventHandler<BasicReturnEventArgs> BasicReturnEvent;

        void Connect();
        void Disconnect();
        void Send(IVconMessage vconMessage);
        void SetParameters(string hostname, string username, string password, string vhost, string exchange, string sessionid);
    }
}