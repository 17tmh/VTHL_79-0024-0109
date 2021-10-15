using RabbitMQ.Client.Events;
using System;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;


namespace Vcon.Rmq
{
    public interface IRmqConnectionProvider: IDisposable
    {
        string HostName { get; }
        string Password { get; }
        string UserName { get; }

        event EventHandler<BasicDeliverEventArgs> ReceivedControl;
        event EventHandler<BasicDeliverEventArgs> ReceivedDirectRequest;
        event EventHandler<BasicDeliverEventArgs> ReceivedSubscribeRequest;
        event EventHandler<BasicDeliverEventArgs> ReceivedUnsubscribeRequest;

        event EventHandler<BasicReturnEventArgs> BasicReturnEvent;

        void Connect();
        void Disconnect();
        void Send(IVconMessage vconMessage);
    }
}