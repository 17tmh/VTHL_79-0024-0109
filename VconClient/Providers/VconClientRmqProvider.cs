using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.VconEventArgs;
using System.Diagnostics;

namespace VconClient.Providers
{
    public class VconClientRmqProvider : IVconClientRmqProvider, IDisposable
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string SessionId { get; private set; }

        public string QueueName { get; private set; }

        public event EventHandler<VconMessageEventArgs> VconMessageReceived;
        public event EventHandler<VconMessageSentEventArgs> VconMessageSent;
        public event EventHandler<BasicReturnEventArgs> BasicReturnEvent;
        public event EventHandler<ShutdownEventArgs> ShutdownEvent;

        private JsonHandler _jsonHandler;

        private ConnectionFactory _connectionFactory;
        private IConnection _connection;
        private IModel _channel;
        private EventingBasicConsumer _consumer;

        public VconClientRmqProvider()
        {
            // Provide default values for development.
            HostName = "localhost";
            UserName = "vconclient_user";
            Password = "vconclient_pw";
            SessionId = "DefaultSessionId";

            _jsonHandler = new JsonHandler();

            _connectionFactory = new ConnectionFactory();
            _connection = null;
            _channel = null;
            _consumer = null;
        }

        public void Connect(string hostname, string username, string password, string sessionid)
        {
            HostName = hostname;
            UserName = username;
            Password = password;
            SessionId = sessionid;

            QueueName = $"{VconBase.VconClientsQueueNamePrefix}.{SessionId}";

            // Compose connection string
            _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{VconBase.VconVirtualHost}");

            // Create connection and model
            _connection = _connectionFactory.CreateConnection();
            _channel = _connection.CreateModel();

            VconBase.DeclareExchange(_channel);
            VconBase.DeclareQueue(_channel, QueueName);

            // Bind to queue with routing keys
            _channel.QueueBind(QueueName, VconBase.VconExchange, ControlAndStatusResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            _channel.QueueBind(QueueName, VconBase.VconExchange, ObjectResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            _channel.QueueBind(QueueName, VconBase.VconExchange, SubscribeResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            _channel.QueueBind(QueueName, VconBase.VconExchange, SubscriptionDataAsync.GetRountingKeyForQueueBindingByClient(SessionId), null);
            _channel.QueueBind(QueueName, VconBase.VconExchange, UnsubscribeResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);

            _consumer = new EventingBasicConsumer(_channel);
            _consumer.Received += (model, ea) =>
            {
                string json = Encoding.UTF8.GetString(ea.Body.ToArray());

                if(ParsingResult.ValidVconMessage == _jsonHandler.TryParseJson(json, out IVconMessage vconMessage))
                {
                    Debug.Assert(vconMessage.GetRountingKeyForSending() == ea.RoutingKey);
                    VconMessageReceived?.Invoke(this, new VconMessageEventArgs(vconMessage));
                }
                else
                {
                    // Ignore
                }
            };

            _channel.BasicConsume(QueueName, autoAck: true, consumer: _consumer);

            _channel.ConfirmSelect();
            _channel.BasicReturn += (model, ea) =>
            {
                BasicReturnEvent?.Invoke(model, ea);
            };

            _connection.ConnectionShutdown += (sender, ea) =>
             {
                 ShutdownEvent?.Invoke(sender, ea);
             };
        }

        public void Disconnect()
        {
            _channel?.Close();
            _connection?.Close();
            
            _channel?.Dispose();
            _connection?.Dispose();

            _connection = null;
            _channel = null;
            _consumer = null;
        }

        public void Dispose()
        {
            Disconnect();
        }

        public void Send(string json)
        {
            ParsingResult parsingResult = _jsonHandler.TryParseJson(json, out IVconMessage vconMessage);

            if(parsingResult == ParsingResult.ValidVconMessage)
            {
                Debug.Assert(vconMessage.Header.Type == vconMessage.GetType().Name);
                vconMessage.Header.SetSessionId(SessionId);
                string compactJson = vconMessage.SerializeToJson();
                _channel.BasicPublish(VconBase.VconExchange, vconMessage.GetRountingKeyForSending(), mandatory: true, basicProperties: null, Encoding.UTF8.GetBytes(compactJson));
            }

            VconMessageSent?.Invoke(this, new VconMessageSentEventArgs(parsingResult, vconMessage));
        }
    }
}
