using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vcon.Rmq;
using Vcon.Udp;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;

namespace Vcon
{
    public static class ContainerConfig
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<VconApp>().As<IVconApp>();
            builder.RegisterType<JsonHandler>().As<IJsonHandler>();
            builder.RegisterType<RmqConnectionProvider>().As<IRmqConnectionProvider>();
            builder.RegisterType<SubscriptionsList>().As<ISubscriptionsList>();
            builder.RegisterType<UdpTransferHandler>().As<IUdpTransferHandler>();

            return builder.Build();
        }
    }
}
