using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using VthlLibrary.Vcon;
using System.Diagnostics;

namespace VconListener.Providers
{
    public class VconListenerRmqProvider : IDisposable, IVconListenerRmqProvider
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string ListenerId { get; private set; }

        public string QueueName { get; private set; }

        public event EventHandler<VconMessageEventArgs> VconMessageReceived;
        public event EventHandler<ShutdownEventArgs> ShutdownEvent;
        public event EventHandler<CallbackExceptionEventArgs> ChannelOrConnectionException;

        private JsonToObjectConverter _jsonToObjectConverter;

        private ConnectionFactory _connectionFactory;
        private IConnection _connection;
        private IModel _channel;

        public VconListenerRmqProvider()
        {
            // Provide default values for development.
            HostName = "localhost";
            UserName = "vconlistener_user";
            Password = "vconlistener_pw";
            ListenerId = "DefaultListenerId";

            _jsonToObjectConverter = new JsonToObjectConverter();

            _connectionFactory = new ConnectionFactory();
            _connection = null;
            _channel = null;
        }

        public void Connect(string hostname, string username, string password, string listenerId)
        {
            HostName = hostname;
            UserName = username;
            Password = password;
            ListenerId = listenerId;

            QueueName = $"{VconBase.VconListenerQueueNamePrefix}.{ListenerId}";

            _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{VconBase.VconVirtualHost}");

            _connection = _connectionFactory.CreateConnection();
            _channel = _connection.CreateModel();

            VconBase.DeclareExchange(_channel);
            VconBase.DeclareQueue(_channel, QueueName);

            _channel.CallbackException += (sender, ea) => ChannelOrConnectionException?.Invoke(sender, ea);

            _connection.CallbackException += (sender, ea) => ChannelOrConnectionException?.Invoke(sender, ea);

            _connection.ConnectionShutdown += (sender, ea) => ShutdownEvent?.Invoke(sender, ea);

            EventingBasicConsumer _consumer = new EventingBasicConsumer(_channel);
            _consumer.Received += (_, ea) =>
            {
                string json = Encoding.UTF8.GetString(ea.Body.ToArray());

                if (ParsingResult.ValidVconMessage == _jsonToObjectConverter.TryParseJson(json, out IVconMessage vconMessage))
                {
                    Debug.Assert(vconMessage.GetRountingKeyForSending() == ea.RoutingKey);
                    VconMessageReceived?.Invoke(this, new VconMessageEventArgs(vconMessage));
                }
                else
                {
                    throw new Exception("Received message that did not appear to be a valid VCON message.");
                }
            };

            _channel.BasicConsume(QueueName, autoAck: true, consumer: _consumer);
        }

        public void AddBinding(string routingKey)
        {
            _channel.QueueBind(QueueName, VconBase.VconExchange, routingKey, null);
        }

        public void Disconnect()
        {
            _channel?.Close();
            _connection?.Close();

            _channel?.Dispose();
            _connection?.Dispose();

            _connection = null;
            _channel = null;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
