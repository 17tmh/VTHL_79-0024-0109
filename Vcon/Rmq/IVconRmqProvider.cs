using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;


namespace Vcon.Rmq
{
    public interface IVconRmqProvider: IDisposable
    {
        string HostName { get; }
        string Password { get; }
        string UserName { get; }

        event EventHandler<VconMessageEventArgs> VconMessageReceived;
        //event EventHandler<VconMessageSentEventArgs> VconMessageSent;

        event EventHandler<BasicDeliverEventArgs> ReceivedControl;
        event EventHandler<BasicDeliverEventArgs> ReceivedDirectRequest;
        event EventHandler<BasicDeliverEventArgs> ReceivedSubscribeRequest;
        event EventHandler<BasicDeliverEventArgs> ReceivedUnsubscribeRequest;
        
        event EventHandler<BasicReturnEventArgs> BasicReturnEvent;
        event EventHandler<ShutdownEventArgs> ShutdownEvent;

        void Connect();
        void Disconnect();
        void Send(IVconMessage vconMessage);
    }
}