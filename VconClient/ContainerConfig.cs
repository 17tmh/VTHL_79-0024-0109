using Autofac;
using VconClient.Presenters;
using VconClient.Providers;
using VconClient.Views;

namespace VconClient
{
    public static class ContainerConfig
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            // Models
            // Empty. Probably models should not be part of dependency injection
            // Providers
            builder.RegisterType<VconClientRmqProvider>().As<IVconClientRmqProvider>();
            // Presenters
            builder.RegisterType<RmqCredentialsPresenter>().As<IRmqCredentialsPresenter>();
            builder.RegisterType<MainPresenter>().As<IMainPresenter>();
            builder.RegisterType<InfoPresenter>().As<IInfoPresenter>();
            // Views
            builder.RegisterType<RmqCredentialsView>().As<IRmqCredentialsView>();
            builder.RegisterType<MainView>().As<IMainView>();
            builder.RegisterType<InfoView>().As<IInfoView>();

            return builder.Build();
        }
    }
}
