using RabbitMQ.Client.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VconListener.Providers;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Async;

namespace VconListener.Presteners
{
    public class MainPresenter : IMainPresenter
    {
        private IMainView _mainView;
        private IVconListenerRmqProvider _vconListenerRmqProvider;
        private IRmqCredentialsPresenter _rmqCredentialsPresenter;

        public MainPresenter()
        {
            _mainView = new MainView();
            _vconListenerRmqProvider = new VconListenerRmqProvider();
            _rmqCredentialsPresenter = new RmqCredentialsPresenter();

            PrintWelcomeMessage();
            SubscribeToEvents();
        }

        public IMainView GetMainView()
        {
            return _mainView;
        }

        private void PrintWelcomeMessage()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Welcome to {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product}.");
            sb.AppendLine("");
            sb.AppendLine("Click button \"Info\" to get further information.");
            sb.AppendLine("Click button \"Connect\" to connect with VCON.");
            sb.AppendLine("");
            sb.AppendLine("###################################");

            _mainView.StatusTextBoxAppend(sb.ToString());
        }

        private void SubscribeToEvents()
        {

            _mainView.ConnectButtonClicked += (_, _) => _rmqCredentialsPresenter.ShowView(_vconListenerRmqProvider.HostName,
                                                                                          _vconListenerRmqProvider.UserName,
                                                                                          _vconListenerRmqProvider.Password,
                                                                                          _vconListenerRmqProvider.ListenerId);

            _mainView.DisonnectButtonClicked += (_, _) =>
            {
                _vconListenerRmqProvider.Disconnect();
                _mainView.SetButtonsEnable(true, false, false);
                _mainView.StatusTextBoxAppendLine("RMQ: Disconnected.");
            };

            _mainView.AddButtonClicked += (_, ea) =>
            {
                if(ea.StringInput == "")
                {
                    _mainView.StatusTextBoxAppendLine($"Invalid input.");
                }
                else
                {
                    string routingKey = MeasurementDataAsync.GetRountingKeyForQueueBindingByListener(ea.StringInput);
                    _vconListenerRmqProvider.AddBinding(routingKey);
                    _mainView.StatusTextBoxAppendLine($"Added binding for routing key:");
                    _mainView.StatusTextBoxAppendLine($"{routingKey}");
                }
            };

            _vconListenerRmqProvider.VconMessageReceived += (_, ea) =>
            {
                _mainView.ReceiveTextBoxAppendLine(ea.VconMessage.SerializeToJson(true));
            };

            _rmqCredentialsPresenter.RmqParametersAvailable += async (_, ea) => await EstablishConnectionAsync(ea);
        }

        private async Task EstablishConnectionAsync(RmqParamsAvailableEventArgs ea)
        {
            CancellationTokenSource cts = new CancellationTokenSource(); // CancellationTokenSource is thread-safe!

            Task SetUpConnection = Task.Run(() =>
            {
                try
                {
                    _mainView.SetButtonsEnable(false, false, false);
                    _vconListenerRmqProvider.Connect(ea.HostName, ea.UserName, ea.Password, ea.SessionOrListenerId);
                    _mainView.StatusTextBoxAppendLine($"RMQ: Connection established. Declared queue \"{_vconListenerRmqProvider.QueueName}\" with bindings.");
                    _mainView.SetButtonsEnable(false, true, true);
                }
                catch (BrokerUnreachableException ex)
                {
                    _mainView.StatusTextBoxAppendLine($"RMQ: Error occurred while connecting:");
                    _mainView.StatusTextBoxAppendLine(ex.Message);
                    _mainView.SetButtonsEnable(true, false, false);
                    _vconListenerRmqProvider.Disconnect();
                }
                finally
                {
                    cts.Cancel();
                }
            });

            Task ShowThatYouAreAlive = Task.Run(async () =>
            {
                do
                {
                    try
                    {
                        _mainView.StatusTextBoxAppendLine($"RMQ: Trying to connect ...");
                        await Task.Delay(TimeSpan.FromMilliseconds(500), cts.Token); // Delay is terminated by cts
                    }
                    catch (TaskCanceledException)
                    {
                        // Task.Delay was cancelled.
                    }
                } while (cts.Token.IsCancellationRequested == false);
            });

            await Task.WhenAll(new Task[] { SetUpConnection, ShowThatYouAreAlive });
        }
    }
}
