using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;


namespace VconClient.Providers
{
    public class RmqConnectionProvider : IRmqConnectionProvider, IDisposable
    {
        public readonly string VconControlRoutingKey;
        public readonly string VconDirectRequestRoutingKey;
        public readonly string VconSubscribeRequestRoutingKey;
        public readonly string VconUnsubscribeRequestRoutingKey;

        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string Vhost { get; private set; }
        public string ExchangeName { get; private set; }
        public string SessionId { get; private set; }

        ConnectionFactory _connectionFactory;
        IConnection _connection;
        IModel _channel;
        EventingBasicConsumer _consumer;

        JsonHandler _jsonHandler;

        public event EventHandler<StatusEventArgs> ReceivedStatus;
        public event EventHandler<DirectResponseEventArgs> ReceivedDirectResponse;
        public event EventHandler<SubscribeResponseEventArgs> ReceivedSubscribeResponse;
        public event EventHandler<PeriodicDataEventArgs> ReceivedPeriodicData;
        public event EventHandler<UnsubscribeResponseEventArgs> ReceivedUnsubscribeResponse;

        public event EventHandler<MessageSentEventArgs> SentMessage;

        public event EventHandler<BasicReturnEventArgs> BasicReturnEvent;

        public event EventHandler<ShutdownEventArgs> ShutdownEvent;

        public RmqConnectionProvider()
        {
            VconControlRoutingKey = "vcon.command.control";
            VconDirectRequestRoutingKey = "vcon.command.direct-request";
            VconSubscribeRequestRoutingKey = "vcon.command.subscribe-request";
            VconUnsubscribeRequestRoutingKey = "vcon.command.unsubscribe-request";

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

            // Declare queue
            _channel.QueueDeclare(queue: SessionId, durable: false, exclusive: true, autoDelete: true, arguments: null);

            // Bind to queue with routing keys
            _channel.QueueBind(queue: SessionId, exchange: ExchangeName, routingKey: $"vcon.event.{SessionId}.status", arguments: null);
            _channel.QueueBind(queue: SessionId, exchange: ExchangeName, routingKey: $"vcon.event.{SessionId}.direct-response", arguments: null);
            _channel.QueueBind(queue: SessionId, exchange: ExchangeName, routingKey: $"vcon.event.{SessionId}.subscribe-response", arguments: null);
            _channel.QueueBind(queue: SessionId, exchange: ExchangeName, routingKey: $"vcon.event.{SessionId}.periodic-data", arguments: null);
            _channel.QueueBind(queue: SessionId, exchange: ExchangeName, routingKey: $"vcon.event.{SessionId}.unsubscribe-response", arguments: null);

            _consumer = new EventingBasicConsumer(_channel);
            _consumer.Received += (model, ea) =>
            {
                string json = Encoding.UTF8.GetString(ea.Body.ToArray());

                // MesseageType should be well known at this point! --> Use
                // JsonHandler.ParsingResult TryParseJson<T>(string json, out T output);
                if (ea.RoutingKey == $"vcon.event.{SessionId}.status")
                {
                    if (_jsonHandler.TryParseJson(json, out VconStatus status) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedStatus?.Invoke(model, new StatusEventArgs(status));
                    }
                    else
                    {
                        // Error handling: Do nothing!
                    }
                }
                else if (ea.RoutingKey == $"vcon.event.{SessionId}.direct-response")
                {
                    if (_jsonHandler.TryParseJson(json, out VconDirectResponse directResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedDirectResponse?.Invoke(model, new DirectResponseEventArgs(directResponse));
                    }
                }
                else if (ea.RoutingKey == $"vcon.event.{SessionId}.subscribe-response")
                {
                    if (_jsonHandler.TryParseJson(json, out VconSubscribeResponse subscribeResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedSubscribeResponse?.Invoke(model, new SubscribeResponseEventArgs(subscribeResponse));
                    }
                }
                else if (ea.RoutingKey == $"vcon.event.{SessionId}.periodic-data")
                {
                    if (_jsonHandler.TryParseJson(json, out VconPeriodicData periodicData) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedPeriodicData?.Invoke(model, new PeriodicDataEventArgs(periodicData));
                    }
                }
                else if (ea.RoutingKey == $"vcon.event.{SessionId}.unsubscribe-response")
                {
                    if (_jsonHandler.TryParseJson(json, out VconUnsubscribeResponse unsubscribeResponse) == ParsingResult.ValidVconMessage)
                    {
                        ReceivedUnsubscribeResponse?.Invoke(model, new UnsubscribeResponseEventArgs(unsubscribeResponse));
                    }
                }
                else
                {
                    // Should not happen
                }
            };


            _channel.BasicConsume(queue: SessionId, autoAck: true, consumer: _consumer);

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
            // MesseageType unknown at this point! --> Cannot use
            // JsonHandler.ParsingResult TryParseJson<T>(string json, out T output);
            // but must use
            // JsonHandler.ParsingResult TryParseJson(string json, out IVconMessage output);

            ParsingResult result = _jsonHandler.TryParseJson(input, out IVconMessage vconMessage);

            switch (result)
            {
                case ParsingResult.ValidVconMessage:

                    // Use your own SessionId of the connection
                    vconMessage.Header.SetSessionId(SessionId);

                    //string jsonstring = JsonConvert.SerializeObject(vconMessage, Formatting.None);
                    string jsonstring = vconMessage.SerializeToJson();
                    var body = Encoding.UTF8.GetBytes(jsonstring);
                    



                    if(vconMessage is VconControl)
                    {
                        _channel.BasicPublish(exchange: ExchangeName, routingKey: VconControlRoutingKey, basicProperties: null, body: body, mandatory: true);
                        SentMessage?.Invoke(this, new MessageSentEventArgs("RMQ: Control sent.", vconMessage.GetType()));
                    }
                    else if(vconMessage is VconDirectRequest)
                    {
                        _channel.BasicPublish(exchange: ExchangeName, routingKey: VconDirectRequestRoutingKey, basicProperties: null, body: body, mandatory: true);
                        SentMessage?.Invoke(this, new MessageSentEventArgs("RMQ: DirectRequest sent.", vconMessage.GetType()));
                    }
                    else if (vconMessage is VconSubscribeRequest)
                    {
                        _channel.BasicPublish(exchange: ExchangeName, routingKey: VconSubscribeRequestRoutingKey, basicProperties: null, body: body, mandatory: true);
                        SentMessage?.Invoke(this, new MessageSentEventArgs("RMQ: SubscribeRequest sent.", vconMessage.GetType()));
                    }
                    else if (vconMessage is VconUnsubscribeRequest)
                    {
                        _channel.BasicPublish(exchange: ExchangeName, routingKey: VconUnsubscribeRequestRoutingKey, basicProperties: null, body: body, mandatory: true);
                        SentMessage?.Invoke(this, new MessageSentEventArgs("RMQ: UnsubscribeRequest sent.", vconMessage.GetType()));
                    }


                    break;
                case ParsingResult.JsonSyntaxError:
                    SentMessage?.Invoke(this, new MessageSentEventArgs("No valid JSON.", null));
                    break;
                case ParsingResult.VconMessageSyntaxError:
                    SentMessage?.Invoke(this, new MessageSentEventArgs("NO valid VCON message.", null));
                    break;
                default:
                    break;
            }
        }
    }
}
