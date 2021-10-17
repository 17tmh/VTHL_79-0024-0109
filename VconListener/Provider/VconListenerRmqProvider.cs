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
        //public event EventHandler<VconMessageSentEventArgs> VconMessageSent;
        //public event EventHandler<VconMessageEventArgs> NoRouteEvent;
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

            _channel.QueueBind(QueueName, VconBase.VconExchange, $"{VconBase.RoutingKeyPrefixFromVcon}.{VconBase.RoutingKeyToListener}.TesMeasurement", null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, ControlAndStatusResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, ObjectResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, BitResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, SubscribeResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, MeasurementResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, UnsubscribeResponse.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, SubscriptionDataAsync.GetRountingKeyForQueueBindingByClient(SessionId), null);
            //_channel.QueueBind(QueueName, VconBase.VconExchange, MeasurementDataAsync.GetRountingKeyForQueueBindingByClient(SessionId), null);

            //_channel.ConfirmSelect();
            //_channel.BasicReturn += (sender, ea) =>
            //{
            //    string json = Encoding.UTF8.GetString(ea.Body.ToArray());

            //    if (ParsingResult.ValidVconMessage == _jsonToObjectConverter.TryParseJson(json, out IVconMessage vconMessage))
            //    {
            //        Debug.Assert(vconMessage.GetRountingKeyForSending() == ea.RoutingKey);
            //        if (ea.ReplyCode == VconBase.AmqpReplyCodeNoRoute)
            //        {
            //            NoRouteEvent?.Invoke(sender, new VconMessageEventArgs(vconMessage));
            //        }
            //        else
            //        {
            //            throw new Exception("BasicReturn event with unhandled ReplyCode.");
            //        }
            //    }
            //};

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

        //public void Send(string json)
        //{
        //    ParsingResult parsingResult = _jsonToObjectConverter.TryParseJson(json, out IVconMessage vconMessage);

        //    if (parsingResult == ParsingResult.ValidVconMessage)
        //    {
        //        Debug.Assert(vconMessage.Header.Type == vconMessage.GetType().Name);
        //        vconMessage.Header.SetSessionId(SessionId);
        //        string compactJson = vconMessage.SerializeToJson();
        //        _channel.BasicPublish(VconBase.VconExchange, vconMessage.GetRountingKeyForSending(), mandatory: true, basicProperties: null, Encoding.UTF8.GetBytes(compactJson));
        //    }

        //    VconMessageSent?.Invoke(this, new VconMessageSentEventArgs(parsingResult, vconMessage));
        //}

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
