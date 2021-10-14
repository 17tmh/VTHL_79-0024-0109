using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using System;
using System.Text;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.VconEventArgs;


namespace Vcon.Rmq
{
    public class RmqConnectionProvider : IRmqConnectionProvider
    {
        const string QueueName = "vcon_queue";
        const string RoutingKeyControl = "vcon.command.control";
        const string RoutingKeyDirectRequest = "vcon.command.direct-request";
        const string RoutingKeySubscribeRequest = "vcon.command.subscribe-request";
        const string RoutingKeyUnsubscribeRequest = "vcon.command.unsubscribe-request";

        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string Vhost { get; private set; }
        public string ExchangeName { get; private set; }

        ConnectionFactory _connectionFactory;
        IConnection _connection; // IDisposable
        IModel _channel;         //IDisposable
        EventingBasicConsumer _consumer;

        public event EventHandler<BasicDeliverEventArgs> ReceivedControl;
        public event EventHandler<BasicDeliverEventArgs> ReceivedDirectRequest;
        public event EventHandler<BasicDeliverEventArgs> ReceivedSubscribeRequest;
        public event EventHandler<BasicDeliverEventArgs> ReceivedUnsubscribeRequest;

        public event EventHandler<BasicReturnEventArgs> BasicReturnEvent;

        public RmqConnectionProvider()
        {
            // Default values
            HostName = "host.docker.internal"; // for Docker
                                               // for Windowds: works because of entries to hosts file by Docker Desktop
            UserName = "vconclient_user";
            Password = "vconclient_pw";
            Vhost = "voith.vhost";
            ExchangeName = "vcon.exchange";

            _connectionFactory = new ConnectionFactory();
            _connection = null;
            _channel = null;
            _consumer = null;
        }

        public void SetParameters(string hostname, string username, string password, string vhost, string exchange, string sessionid)
        {
            HostName = hostname;
            UserName = username;
            Password = password;
            Vhost = vhost;
            ExchangeName = exchange;
        }

        public void Connect()
        {
            try
            {
                Log.Information("RMQ: Connecting to RabbitQM / MessageBus.");

                _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{Vhost}");

                _connection = _connectionFactory.CreateConnection();
                _channel = _connection.CreateModel();

                _channel.ExchangeDeclare(ExchangeName, "direct", false, true, null);

                _channel.QueueDeclare(queue: QueueName, durable: false, exclusive: true, autoDelete: true, arguments: null);
                Log.Information($"RMQ: Declared queue \"{QueueName}\"");

                _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeyControl, arguments: null);
                _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeyDirectRequest, arguments: null);
                _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeySubscribeRequest, arguments: null);
                _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeyUnsubscribeRequest, arguments: null);
                Log.Information($"RMQ: Queue bindings set up.");

                _consumer = new EventingBasicConsumer(_channel);

                _consumer.Received += (model, ea) =>
                {
                    switch (ea.RoutingKey)
                    {
                        case RoutingKeyControl:
                            Log.Information("RMQ: Control received.");
                            ReceivedControl?.Invoke(model, ea);
                            break;
                        case RoutingKeyDirectRequest:
                            Log.Information("RMQ: DirectRequest received.");
                            ReceivedDirectRequest?.Invoke(model, ea);
                            break;
                        case RoutingKeySubscribeRequest:
                            Log.Information("RMQ: SubscribeRequest received.");
                            ReceivedSubscribeRequest?.Invoke(model, ea);
                            break;
                        case RoutingKeyUnsubscribeRequest:
                            Log.Information("RMQ: UnsubscribeRequest received.");
                            ReceivedUnsubscribeRequest?.Invoke(model, ea);
                            break;
                        default:
                            // Ignore
                            break;
                    }
                };

                string consumerTag = _channel.BasicConsume(queue: QueueName, autoAck: true, consumer: _consumer);

                _channel.ConfirmSelect();
                _channel.BasicReturn += (model, ea) =>
                {
                    BasicReturnEvent?.Invoke(model, ea);
                };


                Log.Information("RMQ: Connection established.");
            }
            catch (Exception ex)
            {
                throw new Exception("RMQ: Connection failed.", ex);
            }
        }

        public void Send(IVconMessage vconMessage)
        {
            //string message = JsonConvert.SerializeObject(vconMessage, Formatting.None);
            string message = vconMessage.SerializeToJson();
            var body = Encoding.UTF8.GetBytes(message);
            string sessionId = vconMessage.Header.SessionId;

            if (vconMessage is ControlAndStatusResponse)
            {
                _channel.BasicPublish(exchange: ExchangeName, routingKey: $"vcon.event.{sessionId}.status", basicProperties: null, body: body, mandatory: true);
                Log.Information("RMQ: Status sent.");
            }
            else if (vconMessage is ObjectResponse)
            {
                _channel.BasicPublish(exchange: ExchangeName, routingKey: $"vcon.event.{sessionId}.direct-response", basicProperties: null, body: body, mandatory: true);
                Log.Information("RMQ: DirectResponse sent.");
            }
            else if (vconMessage is SubscriptionDataAsync)
            {
                _channel.BasicPublish(exchange: ExchangeName, routingKey: $"vcon.event.{sessionId}.periodic-data", basicProperties: null, body: body, mandatory: true);
                Log.Information("RMQ: PeriodicData sent.");
            }
            else if (vconMessage is SubscribeResponse)
            {
                _channel.BasicPublish(exchange: ExchangeName, routingKey: $"vcon.event.{sessionId}.subscribe-response", basicProperties: null, body: body, mandatory: true);
                Log.Information("RMQ: SubscribeResponse sent.");
            }
            else if (vconMessage is UnsubscribeResponse)
            {
                _channel.BasicPublish(exchange: ExchangeName, routingKey: $"vcon.event.{sessionId}.unsubscribe-response", basicProperties: null, body: body, mandatory: true);
                Log.Information("RMQ: UnsubscribeResponse sent.");
            }
            else
            {
                throw new Exception("Invalid type of vconMessage");
            }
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
    }
}
