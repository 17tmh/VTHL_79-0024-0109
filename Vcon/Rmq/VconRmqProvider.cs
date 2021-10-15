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
using System.Diagnostics;

namespace Vcon.Rmq
{
    public class VconRmqProvider : IVconRmqProvider
    {
        public string HostName { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }

        public event EventHandler<VconMessageEventArgs> VconMessageReceived;
        public event EventHandler<VconMessageEventArgs> VconMessageSent;

        public event EventHandler<BasicDeliverEventArgs> ReceivedControl;
        public event EventHandler<BasicDeliverEventArgs> ReceivedDirectRequest;
        public event EventHandler<BasicDeliverEventArgs> ReceivedSubscribeRequest;
        public event EventHandler<BasicDeliverEventArgs> ReceivedUnsubscribeRequest;

        public event EventHandler<VconMessageEventArgs> NoRouteErrorEvent;
        public event EventHandler<ShutdownEventArgs> ShutdownEvent;
        

        private IJsonToObjectConverter _jsonToObjectConverter;

        private ConnectionFactory _connectionFactory;
        private IConnection _connection;
        private IModel _channel;
        private EventingBasicConsumer _consumer;


        public VconRmqProvider()
        {
            _jsonToObjectConverter = new JsonToObjectConverter();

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

            // Compose connection string
            _connectionFactory.Uri = new Uri($"amqp://{UserName}:{Password}@{HostName}/{VconBase.VconVirtualHost}");

            // Create connection and channel
            _connection = _connectionFactory.CreateConnection();
            _channel = _connection.CreateModel();

            VconBase.DeclareExchange(_channel);
            VconBase.DeclareQueue(_channel, VconBase.VconQueueName);
          
            _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, ControlAndStatusRequest.GetRountingKeyForQueueBindingByVcon(), null);
            _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, ObjectRequest.GetRountingKeyForQueueBindingByVcon(), null);
            _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, ObjectSubscribeRequest.GetRountingKeyForQueueBindingByVcon(), null);
            _channel.QueueBind(VconBase.VconQueueName, VconBase.VconExchange, UnsubscribeRequest.GetRountingKeyForQueueBindingByVcon(), null);
            
            _consumer = new EventingBasicConsumer(_channel);
            _consumer.Received += (model, ea) =>
            {
                string json = Encoding.UTF8.GetString(ea.Body.ToArray());

                if (ParsingResult.ValidVconMessage == _jsonToObjectConverter.TryParseJson(json, out IVconMessage vconMessage))
                {
                    Debug.Assert(vconMessage.GetRountingKeyForSending() == ea.RoutingKey);
                    VconMessageReceived?.Invoke(this, new VconMessageEventArgs(vconMessage));
                }
                else
                {
                    // Ignore
                }


                if (ea.RoutingKey == ControlAndStatusRequest.GetRountingKeyForQueueBindingByVcon())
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

                _channel.BasicConsume(queue: VconBase.VconQueueName, autoAck: true, consumer: _consumer);

                _channel.ConfirmSelect();
                _channel.BasicReturn += (sender, ea) =>
                {
                    string json = Encoding.UTF8.GetString(ea.Body.ToArray());

                    if (ParsingResult.ValidVconMessage == _jsonToObjectConverter.TryParseJson(json, out IVconMessage vconMessage))
                    {
                        Debug.Assert(vconMessage.GetRountingKeyForSending() == ea.RoutingKey);
                        if (ea.ReplyText == "NO_ROUTE")
                        {
                            NoRouteErrorEvent?.Invoke(sender, new VconMessageEventArgs(vconMessage));
                            return;
                        }
                    }
                    throw new Exception();
                };

            _connection.ConnectionShutdown += (sender, ea) =>
            {
                ShutdownEvent?.Invoke(sender, ea);
            };
        }

        public void Send(IVconMessage vconMessage)
        {
            string compactJson = vconMessage.SerializeToJson();
            _channel.BasicPublish(VconBase.VconExchange, vconMessage.GetRountingKeyForSending(), mandatory: true, basicProperties: null, Encoding.UTF8.GetBytes(compactJson));
            VconMessageSent?.Invoke(this, new VconMessageEventArgs(vconMessage));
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
