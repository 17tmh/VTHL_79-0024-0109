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
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string Vhost { get; private set; }
        public string ExchangeName { get; private set; }

        private string _queueName;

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

                _queueName = _channel.QueueDeclare(queue: "", durable: false, exclusive: true, autoDelete: true, arguments: null);
                Log.Information($"RMQ: Declared queue \"{_queueName}\"");

                _channel.QueueBind(_queueName, ExchangeName, ControlAndStatusRequest.GetRountingKeyForReceivingByVcon(), null);
                _channel.QueueBind(_queueName, ExchangeName, ObjectRequest.GetRountingKeyForReceivingByVcon(), null);
                _channel.QueueBind(_queueName, ExchangeName, ObjectSubscribeRequest.GetRountingKeyForReceivingByVcon(), null);
                _channel.QueueBind(_queueName, ExchangeName, UnsubscribeRequest.GetRountingKeyForReceivingByVcon(), null);

                Log.Information($"RMQ: Queue bindings set up.");

                _consumer = new EventingBasicConsumer(_channel);

                _consumer.Received += (model, ea) =>
                {
                    if(ea.RoutingKey == ControlAndStatusRequest.GetRountingKeyForReceivingByVcon())
                    {
                        Log.Information("RMQ: ControlAndStatusRequest received.");
                        ReceivedControl?.Invoke(model, ea);
                    }
                    else if (ea.RoutingKey == ObjectRequest.GetRountingKeyForReceivingByVcon())
                    {
                        Log.Information("RMQ: ObjectRequest received.");
                        ReceivedDirectRequest?.Invoke(model, ea);
                    }
                    else if (ea.RoutingKey == ObjectSubscribeRequest.GetRountingKeyForReceivingByVcon())
                    {
                        Log.Information("RMQ: ObjectSubscribeRequest received.");
                        ReceivedSubscribeRequest?.Invoke(model, ea);
                    }
                    else if (ea.RoutingKey == UnsubscribeRequest.GetRountingKeyForReceivingByVcon())
                    {
                        Log.Information("RMQ: UnsubscribeRequest received.");
                        ReceivedUnsubscribeRequest?.Invoke(model, ea);
                    }
                    else
                    {
                        throw new Exception();
                    }
                };

                string consumerTag = _channel.BasicConsume(queue: _queueName, autoAck: true, consumer: _consumer);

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
            string message = vconMessage.SerializeToJson();
            var body = Encoding.UTF8.GetBytes(message);
            _channel.BasicPublish(ExchangeName, vconMessage.GetRountingKeyForSending(), true, null, body);

            Log.Information($"RMQ: {vconMessage.Header.Type} sent.");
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
