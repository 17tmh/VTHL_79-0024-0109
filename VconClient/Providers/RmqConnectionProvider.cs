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
    public class RmqConnectionProvider : IRmqConnectionProvider, IDisposable
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string SessionId { get; private set; }

        public string QueueName { get; private set; }

        ConnectionFactory _connectionFactory;
        IConnection _connection;
        IModel _channel;
        EventingBasicConsumer _consumer;

        JsonHandler _jsonHandler;

        public event EventHandler<ControlAndStatusResponseEventArgs> ReceivedControlAndStatusResponse;
        public event EventHandler<ObjectResponseEventArgs> ReceivedObjectResponse;
        public event EventHandler<SubscribeResponseEventArgs> ReceivedSubscribeResponse;
        public event EventHandler<SubscriptionDataAsyncEventArgs> ReceivedSubscriptionDataAsync;
        public event EventHandler<UnsubscribeResponseEventArgs> ReceivedUnsubscribeResponse;

        public event EventHandler<MessageSentEventArgs> SentMessage;

        public event EventHandler<BasicReturnEventArgs> BasicReturnEvent;

        public event EventHandler<ShutdownEventArgs> ShutdownEvent;

        public RmqConnectionProvider()
        {
            // Provide default values for development.
            HostName = "localhost";
            UserName = "vconclient_user";
            Password = "vconclient_pw";
            SessionId = "DefaultSessionId";

            _connectionFactory = new ConnectionFactory();
            _connection = null;
            _channel = null;
            _consumer = null;

            _jsonHandler = new JsonHandler();
        }

        public void Connect(string hostname, string username, string password, string sessionid)
        {
            HostName = hostname;
            UserName = username;
            Password = password;
            SessionId = sessionid;

            // Compose connection string
            _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{VconBase.VconVirtualHost}");

            // Create connection and model
            _connection = _connectionFactory.CreateConnection();
            _channel = _connection.CreateModel();

            VconBase.DeclareExchange(_channel);
            QueueName = $"{VconBase.VconClientsQueueNamePrefix}.{SessionId}";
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

                if (ea.RoutingKey == ControlAndStatusResponse.GetRountingKeyForQueueBindingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out ControlAndStatusResponse status) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedControlAndStatusResponse?.Invoke(model, new ControlAndStatusResponseEventArgs(status));
                    }
                }
                else if (ea.RoutingKey == ObjectResponse.GetRountingKeyForQueueBindingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out ObjectResponse directResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedObjectResponse?.Invoke(model, new ObjectResponseEventArgs(directResponse));
                    }
                }
                else if (ea.RoutingKey == SubscribeResponse.GetRountingKeyForQueueBindingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out SubscribeResponse subscribeResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedSubscribeResponse?.Invoke(model, new SubscribeResponseEventArgs(subscribeResponse));
                    }
                }
                else if (ea.RoutingKey == SubscriptionDataAsync.GetRountingKeyForQueueBindingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out SubscriptionDataAsync periodicData) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedSubscriptionDataAsync?.Invoke(model, new SubscriptionDataAsyncEventArgs(periodicData));
                    }
                }
                else if (ea.RoutingKey == UnsubscribeResponse.GetRountingKeyForQueueBindingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out UnsubscribeResponse unsubscribeResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedUnsubscribeResponse?.Invoke(model, new UnsubscribeResponseEventArgs(unsubscribeResponse));
                    }
                }
                else
                {
                    // Should not happen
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

        public void Send(string input)
        {
            ParsingResult result = _jsonHandler.TryParseJson(input, out IVconMessage vconMessage);

            switch (result)
            {
                case ParsingResult.ValidVconMessage:
                    vconMessage.Header.SetSessionId(SessionId);
                    string jsonstring = vconMessage.SerializeToJson();
                    var body = Encoding.UTF8.GetBytes(jsonstring);
                    string routingKey = vconMessage.GetRountingKeyForSending();
                    _channel.BasicPublish(exchange: VconBase.VconExchange, routingKey: routingKey, basicProperties: null, body: body, mandatory: true);
                    SentMessage?.Invoke(this, new MessageSentEventArgs($"RMQ: {vconMessage.GetType().Name} sent.", vconMessage.GetType()));
                    break;

                case ParsingResult.JsonSyntaxError:
                    SentMessage?.Invoke(this, new MessageSentEventArgs("No valid JSON.", null));
                    break;

                case ParsingResult.VconMessageSyntaxError:
                    SentMessage?.Invoke(this, new MessageSentEventArgs("NO valid VCON message.", null));
                    break;

                default:
                    throw new Exception();
            }
        }
    }
}
