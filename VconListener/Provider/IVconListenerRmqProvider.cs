using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using VthlLibrary.Vcon;

namespace VconListener.Providers
{
    public interface IVconListenerRmqProvider
    {
        string HostName { get; }
        string ListenerId { get; }
        string Password { get; }
        string QueueName { get; }
        string UserName { get; }

        event EventHandler<CallbackExceptionEventArgs> ChannelOrConnectionException;
        event EventHandler<ShutdownEventArgs> ShutdownEvent;
        event EventHandler<VconMessageEventArgs> VconMessageReceived;

        void Connect(string hostname, string username, string password, string listenerId);
        void Disconnect();

        void AddBinding(string routingKey);

        void Dispose();
    }
}