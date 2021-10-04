using System;
using System.Text;
using System.Threading.Tasks;
using VconClient.Views;
using VconClient.Providers;
using System.Reflection;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;
using System.Threading;
using RabbitMQ.Client.Exceptions;

namespace VconClient.Presenters
{
    public class MainPresenter : IMainPresenter
    {
        IMainView _mainView;
        IInfoPresenter _infoPresenter;
        IRmqCredentialsPresenter _rmqCredentialsPresenter;
        IRmqConnectionProvider _rmqConnectionProvider;

        public IMainView GetMainView()
        {
            return _mainView;
        }

        public MainPresenter(IMainView mainView, IInfoPresenter infoPresenter, IRmqCredentialsPresenter rmqCredentialsPresenter, IRmqConnectionProvider rmqConnectionProvider)
        {
            _mainView = mainView;
            _infoPresenter = infoPresenter;
            _rmqCredentialsPresenter = rmqCredentialsPresenter;
            _rmqConnectionProvider = rmqConnectionProvider;

            SubscribeToEvents();
            PrintWelcomeMessage();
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

            _mainView.ReceiveBoxAppendLine(sb.ToString());
        }

        private void SubscribeToEvents()
        {
            // Main View
            _mainView.InfoButtonClicked += (sender, ea) => _infoPresenter.ShowView();
            _mainView.ClearReceiveBoxButtonClicked += (sender, ea) =>
            {
                _mainView.ReceiveBoxClear();
                _mainView.ReceiveDataBoxClear();
            };

            _mainView.ClearSendBoxButtonClicked += (_, _) => _mainView.SendBoxClear();
            _mainView.ConnectButtonClicked += (sender, ea) =>
            {
                _rmqCredentialsPresenter.ShowView(_rmqConnectionProvider.HostName,
                                                  _rmqConnectionProvider.UserName,
                                                  _rmqConnectionProvider.Password,
                                                  _rmqConnectionProvider.Vhost,
                                                  _rmqConnectionProvider.ExchangeName,
                                                  _rmqConnectionProvider.SessionId);
            };

            _mainView.DisonnectButtonClicked += (sender, ea) =>
            {
                _rmqConnectionProvider.Disconnect();
                _mainView.SetConnectDisconnectButtonsEnable(true, false);
                _mainView.ReceiveBoxAppendLine("RMQ: Disconnected.");
            };

            _mainView.SendButtonClicked += (sender, ea) => _rmqConnectionProvider.Send(ea.MyString);

            _mainView.LoadControlButtonClicked += (_, _) =>
            {
                VconControl control = new VconControl();
                //_mainView.SendBoxSetText(JsonConvert.SerializeObject(control, Formatting.Indented));
                _mainView.SendBoxSetText(control.SerializeToJson(true));
            };

            _mainView.LoadUnsubscribeButtonClicked += (_, _) =>
            {
                VconUnsubscribeRequest control = new VconUnsubscribeRequest();
                //_mainView.SendBoxSetText(JsonConvert.SerializeObject(control, Formatting.Indented));
                _mainView.SendBoxSetText(control.SerializeToJson(true));
            };

            _mainView.LoadSubscribeButtonClicked += (_, ea) =>
            {
                ObjDirRequest request = ObjDirRequest.TryBuildFromString(ea.MyString);

                if(request is null)
                {
                    _mainView.SendBoxSetText("Invalid input, try again.");
                }
                else
                {
                    VconSubscribeRequest control = new VconSubscribeRequest((byte)request.RequestResponseCode, request.Address, request.Index, request.Data, 500);
                    //_mainView.SendBoxSetText(JsonConvert.SerializeObject(control, Formatting.Indented));
                    _mainView.SendBoxSetText(control.SerializeToJson(true));
                }
            };

            _mainView.LoadDirectRequestButtonClicked += (_, ea) =>
            {
                ObjDirRequest request = ObjDirRequest.TryBuildFromString(ea.MyString);

                if (request is null)
                {
                    _mainView.SendBoxSetText("Invalid input, try again.");
                }
                else
                {
                    VconDirectRequest control = new VconDirectRequest((byte)request.RequestResponseCode, request.Address, request.Index, request.Data);
                    //_mainView.SendBoxSetText(JsonConvert.SerializeObject(control, Formatting.Indented));
                    _mainView.SendBoxSetText(control.SerializeToJson(true));
                }
            };

            _rmqConnectionProvider.SentMessage += (sender, ea) =>
            {
                if (ea.MyType == typeof(VconControl) || ea.MyType == typeof(VconSubscribeRequest) || ea.MyType == typeof(VconUnsubscribeRequest))
                {
                    _mainView.ReceiveBoxAppendLine(ea.MyString);
                }
                else if (ea.MyType == typeof(VconDirectRequest))
                {
                    _mainView.ReceiveDataBoxAppendLine(ea.MyString);
                }
                else if (ea.MyType is null)
                {
                    _mainView.ReceiveBoxAppendLine(ea.MyString);
                }
                else
                {
                    throw new Exception("Unexpected type");
                }
            };

            _rmqConnectionProvider.BasicReturnEvent += (sender, ea) =>
            {
                _mainView.ReceiveBoxAppendLine($"RMQ: VCON unreachable! Error {ea.ReplyText} for routing key {ea.RoutingKey}.");
            };

            _rmqConnectionProvider.ShutdownEvent += (sender, ea) =>
            {
                if (ea.Initiator == RabbitMQ.Client.ShutdownInitiator.Peer)
                {
                    _mainView.ReceiveBoxAppendLine($"RMQ: Remote peer terminated connection!");
                    _rmqConnectionProvider.Disconnect();
                    _mainView.SetConnectDisconnectButtonsEnable(true, false);
                }
            };

            // RmqCredentialsPresenter
            _rmqCredentialsPresenter.RmqConnectionParametersAvailable += async (sender, ea) => await EstablishConnectionAsync(sender, ea);

            // RmqConnectionProvider
            _rmqConnectionProvider.ReceivedStatus += (sender, e) => 
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: Status received");
                sb.AppendLine("=======================");
                sb.AppendLine(e.Status.SerializeToJson(true));
                sb.AppendLine("=======================");

                _mainView.ReceiveBoxAppendLine(sb.ToString());
            };

            _rmqConnectionProvider.ReceivedDirectResponse += (sender, e) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: DirectResponse received");
                sb.AppendLine("=======================");
                sb.AppendLine(e.DirectResponse.SerializeToJson(true));
                sb.AppendLine("====== Timing ======");

                sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(e.DirectResponse.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {e.DirectResponse.ObjDirFrame.Data}");

                sb.AppendLine("=======================");

                _mainView.ReceiveDataBoxAppendLine(sb.ToString());
            };

            _rmqConnectionProvider.ReceivedPeriodicData += (sender, e) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: PeriodicData received");
                sb.AppendLine("=======================");
                sb.AppendLine(e.PeriodicData.SerializeToJson(true));
                sb.AppendLine("====== Timing ======");     

                foreach (var item in e.PeriodicData.Data)
                {
                    sb.AppendLine($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {item.ObjDirFrame.Data}");
                }
                sb.AppendLine("=======================");

                _mainView.ReceiveDataBoxAppendLine(sb.ToString());
            };

            _rmqConnectionProvider.ReceivedSubscribeResponse += (sender, e) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: SubscribeResponse received");
                sb.AppendLine("=======================");
                sb.AppendLine(e.SubscribeResponse.SerializeToJson(true));
                sb.AppendLine("=======================");

                _mainView.ReceiveBoxAppendLine(sb.ToString());
            };

            _rmqConnectionProvider.ReceivedUnsubscribeResponse += (sender, e) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: UnsubscribeResponse received");
                sb.AppendLine("=======================");
                sb.AppendLine(e.UnsubscribeResponse.SerializeToJson(true));
                sb.AppendLine("=======================");

                _mainView.ReceiveBoxAppendLine(sb.ToString());
            };
        }

        private async Task EstablishConnectionAsync(object sender, ConnectEventArgs ea)
        {
            CancellationTokenSource cts = new CancellationTokenSource(); // CancellationTokenSource is thread-safe!

            Task SetUpConnection = Task.Run(() =>
            {
                try
                {
                    _mainView.SetConnectDisconnectButtonsEnable(false, false);
                    _rmqConnectionProvider.SetParameters(ea.HostName,
                                                         ea.UserName,
                                                         ea.Password,
                                                         ea.VirtualHost,
                                                         ea.ExchangeName,
                                                         ea.SessionId);

                    _rmqConnectionProvider.Connect();
                    //cts.Cancel();
                    _mainView.ReceiveBoxAppendLine($"RMQ: Connection established. Declared queue \"{_rmqConnectionProvider.SessionId}\" with bindings.");
                    _mainView.SetConnectDisconnectButtonsEnable(false, true);
                }
                catch (BrokerUnreachableException ex)
                {
                    //cts.Cancel();
                    _mainView.ReceiveBoxAppendLine($"RMQ: Error occurred while connecting:");
                    _mainView.ReceiveBoxAppendLine(ex.Message);
                    _mainView.SetConnectDisconnectButtonsEnable(true, false);
                    _rmqConnectionProvider.Disconnect();
                }
                catch (Exception ex)
                {
                    _mainView.ReceiveBoxAppendLine(ex.ToString());
                }
                finally
                {
                    cts.Cancel();
                }
            });

            Task ShowThatYouAreAlive = Task.Run(async () => {
                do
                {
                    try
                    {
                        _mainView.ReceiveBoxAppendLine($"RMQ: Trying to connect ...");
                        await Task.Delay(TimeSpan.FromMilliseconds(500), cts.Token); // Delay is terminated by cts
                    }
                    catch (TaskCanceledException){}
                    catch (Exception ex)
                    {
                        _mainView.ReceiveBoxAppendLine(ex.ToString());
                    }
                } while (cts.Token.IsCancellationRequested == false);
            });

            await Task.WhenAll(new Task[] { SetUpConnection, ShowThatYouAreAlive });
        }
    }
}
