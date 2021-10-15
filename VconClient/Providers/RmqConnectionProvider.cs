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
        //public readonly string VconControlRoutingKey;
        //public readonly string VconDirectRequestRoutingKey;
        //public readonly string VconSubscribeRequestRoutingKey;
        //public readonly string VconUnsubscribeRequestRoutingKey;

        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string Vhost { get; private set; }
        public string ExchangeName { get; private set; }
        public string SessionId { get; private set; }

        private string _queueName;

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
            //VconControlRoutingKey = "vcon.command.control";
            //VconDirectRequestRoutingKey = "vcon.command.direct-request";
            //VconSubscribeRequestRoutingKey = "vcon.command.subscribe-request";
            //VconUnsubscribeRequestRoutingKey = "vcon.command.unsubscribe-request";

            // Default values
            HostName = "localhost";
            UserName = "vconclient_user";
            Password = "vconclient_pw";
            Vhost = "voith.vhost";
            ExchangeName = "vcon.exchange";
            SessionId = "DefaultSessionId";

            _connectionFactory = new ConnectionFactory();
            _connection = null;
            _channel = null;
            _consumer = null;

            _jsonHandler = new JsonHandler();


        }

        public void SetParameters(string hostname, string username, string password, string vhost, string exchange, string sessionid)
        {
            HostName = hostname;
            UserName = username;
            Password = password;
            Vhost = vhost;

            ExchangeName = exchange;
            SessionId = sessionid;
        }

        public void Connect()
        {
            // Compose connection string
            _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{Vhost}");
            //_connectionFactory.RequestedHeartbeat = TimeSpan.Zero;
            // Create connection and model
            _connection = _connectionFactory.CreateConnection();
            _channel = _connection.CreateModel();

            // Declare exchange
            _channel.ExchangeDeclare(ExchangeName, "direct", false, true, null);

            // Declare queue
            _queueName = _channel.QueueDeclare("", durable: false, exclusive: true, autoDelete: true, arguments: null);

            // Bind to queue with routing keys
            //_channel.QueueBind(_queueName, ExchangeName, $"vcon.event.{SessionId}.status", null);
            //_channel.QueueBind(_queueName, ExchangeName, $"vcon.event.{SessionId}.direct-response", null);
            //_channel.QueueBind(_queueName, ExchangeName, $"vcon.event.{SessionId}.subscribe-response", null);
            //_channel.QueueBind(_queueName, ExchangeName, $"vcon.event.{SessionId}.periodic-data", null);
            //_channel.QueueBind(_queueName, ExchangeName, $"vcon.event.{SessionId}.unsubscribe-response", null);

            _channel.QueueBind(_queueName, ExchangeName, ControlAndStatusResponse.GetRountingKeyForReceivingByClient(SessionId), null);
            _channel.QueueBind(_queueName, ExchangeName, ObjectResponse.GetRountingKeyForReceivingByClient(SessionId), null);
            _channel.QueueBind(_queueName, ExchangeName, SubscribeResponse.GetRountingKeyForReceivingByClient(SessionId), null);
            _channel.QueueBind(_queueName, ExchangeName, SubscriptionDataAsync.GetRountingKeyForReceivingByClient(SessionId), null);
            _channel.QueueBind(_queueName, ExchangeName, UnsubscribeResponse.GetRountingKeyForReceivingByClient(SessionId), null);

            _consumer = new EventingBasicConsumer(_channel);
            _consumer.Received += (model, ea) =>
            {
                string json = Encoding.UTF8.GetString(ea.Body.ToArray());

                if (ea.RoutingKey == ControlAndStatusResponse.GetRountingKeyForReceivingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out ControlAndStatusResponse status) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedControlAndStatusResponse?.Invoke(model, new ControlAndStatusResponseEventArgs(status));
                    }
                }
                else if (ea.RoutingKey == ObjectResponse.GetRountingKeyForReceivingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out ObjectResponse directResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedObjectResponse?.Invoke(model, new ObjectResponseEventArgs(directResponse));
                    }
                }
                else if (ea.RoutingKey == SubscribeResponse.GetRountingKeyForReceivingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out SubscribeResponse subscribeResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedSubscribeResponse?.Invoke(model, new SubscribeResponseEventArgs(subscribeResponse));
                    }
                }
                else if (ea.RoutingKey == SubscriptionDataAsync.GetRountingKeyForReceivingByClient(SessionId))
                {
                    if (_jsonHandler.TryParseJson(json, out SubscriptionDataAsync periodicData) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedSubscriptionDataAsync?.Invoke(model, new SubscriptionDataAsyncEventArgs(periodicData));
                    }
                }
                else if (ea.RoutingKey == UnsubscribeResponse.GetRountingKeyForReceivingByClient(SessionId))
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


            _channel.BasicConsume(_queueName, autoAck: true, consumer: _consumer);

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
                    _channel.BasicPublish(exchange: ExchangeName, routingKey: routingKey, basicProperties: null, body: body, mandatory: true);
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
