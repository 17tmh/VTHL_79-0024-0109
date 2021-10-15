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
    public class VconRmqProvider : IVconRmqProvider
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }

        ConnectionFactory _connectionFactory;
        IConnection _connection; // IDisposable
        IModel _channel;         //IDisposable
        EventingBasicConsumer _consumer;

        public event EventHandler<BasicDeliverEventArgs> ReceivedControl;
        public event EventHandler<BasicDeliverEventArgs> ReceivedDirectRequest;
        public event EventHandler<BasicDeliverEventArgs> ReceivedSubscribeRequest;
        public event EventHandler<BasicDeliverEventArgs> ReceivedUnsubscribeRequest;

        public event EventHandler<BasicReturnEventArgs> BasicReturnEvent;
        public event EventHandler<VconMessageEventArgs> VconMessageReceived;
        public event EventHandler<ShutdownEventArgs> ShutdownEvent;

        public VconRmqProvider()
        {
            _connectionFactory = new ConnectionFactory();
            _connection = null;
            _channel = null;
            _consumer = null;
        }

        public void Connect()
        {
            // TODO: For now use these hard coded credential. They must be configurable in production version!
            HostName = "host.docker.internal"; // For Docker _and_ for Windows
                                               // Works on Windows because Docker Desktop makes entries to Windows hosts file.
            UserName = "vconclient_user";
            Password = "vconclient_pw";

            try
            {
                Log.Information("RMQ: Connecting to RabbitQM / MessageBus.");

                _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{VconBase.VconVirtualHost}");

                _connection = _connectionFactory.CreateConnection();
                _channel = _connection.CreateModel();

                //_channel.ExchangeDeclare(VconBase.VconExchange, "direct", false, true, null);
                VconBase.DeclareExchange(_channel);

                //_channel.QueueDeclare(queue: "", durable: false, exclusive: true, autoDelete: true, arguments: null);
                VconBase.DeclareQueue(_channel, VconBase.VconQueueName);
          
                Log.Information($"RMQ: Declared queue \"{VconBase.VconQueueName}\"");

                _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, ControlAndStatusRequest.GetRountingKeyForQueueBindingByVcon(), null);
                _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, ObjectRequest.GetRountingKeyForQueueBindingByVcon(), null);
                _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, ObjectSubscribeRequest.GetRountingKeyForQueueBindingByVcon(), null);
                _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, UnsubscribeRequest.GetRountingKeyForQueueBindingByVcon(), null);

                Log.Information($"RMQ: Queue bindings set up.");

                _consumer = new EventingBasicConsumer(_channel);

                _consumer.Received += (model, ea) =>
                {
                    if(ea.RoutingKey == ControlAndStatusRequest.GetRountingKeyForQueueBindingByVcon())
                    {
                        Log.Information("RMQ: ControlAndStatusRequest received.");
                        ReceivedControl?.Invoke(model, ea);
                    }
                    else if (ea.RoutingKey == ObjectRequest.GetRountingKeyForQueueBindingByVcon())
                    {
                        Log.Information("RMQ: ObjectRequest received.");
                        ReceivedDirectRequest?.Invoke(model, ea);
                    }
                    else if (ea.RoutingKey == ObjectSubscribeRequest.GetRountingKeyForQueueBindingByVcon())
                    {
                        Log.Information("RMQ: ObjectSubscribeRequest received.");
                        ReceivedSubscribeRequest?.Invoke(model, ea);
                    }
                    else if (ea.RoutingKey == UnsubscribeRequest.GetRountingKeyForQueueBindingByVcon())
                    {
                        Log.Information("RMQ: UnsubscribeRequest received.");
                        ReceivedUnsubscribeRequest?.Invoke(model, ea);
                    }
                    else
                    {
                        throw new Exception();
                    }
                };

                string consumerTag = _channel.BasicConsume(queue: VconBase.VconQueueName, autoAck: true, consumer: _consumer);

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
            _channel.BasicPublish(VconBase.VconExchange, vconMessage.GetRountingKeyForSending(), true, null, body);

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
