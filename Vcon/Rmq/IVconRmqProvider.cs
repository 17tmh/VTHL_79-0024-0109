using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using VthlLibrary.Vcon;


namespace Vcon.Rmq
{
    public interface IVconRmqProvider: IDisposable
    {
        string HostName { get; }
        string Password { get; }
        string UserName { get; }

        event EventHandler<VconMessageEventArgs> VconMessageReceived;
        event EventHandler<VconMessageEventArgs> VconMessageSent;
        event EventHandler<VconMessageEventArgs> NoRouteErrorEvent;
        event EventHandler<ShutdownEventArgs> ShutdownEvent;
        event EventHandler<CallbackExceptionEventArgs> ChannelOrConnectionException;

        void Connect();
        void Disconnect();
        void Send(IVconMessage vconMessage, bool mandatory = true);
    }
}