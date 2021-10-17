using Autofac;
using Vcon.Rmq;
using Vcon.Udp;

namespace Vcon
{
    public static class ContainerConfig
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<VconApp>().As<IVconApp>();
            builder.RegisterType<VconRmqProvider>().As<IVconRmqProvider>();
            builder.RegisterType<UdpTransferHandler>().As<IUdpTransferHandler>();

            return builder.Build();
        }
    }
}
