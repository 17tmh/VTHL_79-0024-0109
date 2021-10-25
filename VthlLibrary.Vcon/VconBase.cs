using System;
using RabbitMQ.Client;

namespace VthlLibrary.Vcon
{
    public static class VconBase
    {
        public const UInt32 MinSubscriptionPeriod = 1;

        public const string VconVirtualHost = "Voith.VHost";
        public const string VconExchange = "Vcon.Direct";

        public const string VconQueueName = "VconQueue";
        public const string VconClientsQueueNamePrefix = "VconClientQueue";
        public const string VconListenerQueueNamePrefix = "VconListenerQueue";

        public const string RoutingKeyPrefixFromVcon = "Vcon.Event";
        public const string RoutingKeyPrefixToVcon = "Vcon.Command";
        public const string RoutingKeyToListener = "Public";

        /* Returned when RabbitMQ sends back with 'basic.return'
         * when a 'mandatory' message cannot be delivered to any queue.
         * Source: https://www.rabbitmq.com/amqp-0-9-1-reference.html */
        public const UInt16 AmqpReplyCodeNoRoute = 312;

        // Provide this function to make sure that all components (server, client, listener) use the correct parameters.
        public static void DeclareExchange(IModel channel)
        {
            channel.ExchangeDeclare(exchange: VconExchange, type: "direct", durable: false, autoDelete: true, arguments: null);
        }

        // Provide this function to make sure that all components (server, client, listener) use the correct parameters.
        public static void DeclareQueue(IModel channel, string queueName)
        {
            channel.QueueDeclare(queue: queueName, durable: false, exclusive: true, autoDelete: true, arguments: null);
        }


    }
}
