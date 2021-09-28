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


namespace VconClient.Presenters
{
    public class MainPresenter : IMainPresenter
    {
        IMainView _mainView;
        IInfoPresenter _infoPresenter;
        IRmqCredentialsPresenter _rmqCredentialsPresenter;
        IRmqConnectionProvider _rmqConnectionProvider;

        bool _keepWaiting;
        object _keepWaitingLock;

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

            _keepWaitingLock = new object();
            lock(_keepWaitingLock)
            {
                _keepWaiting = true;
            }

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
            _rmqCredentialsPresenter.RmqConnectionParametersAvailable += async (sender, ea) => await PrintWaitingMessageAsync(sender, ea);
            _rmqCredentialsPresenter.RmqConnectionParametersAvailable += async (sender, ea) => await EstablishConnectionAsync(sender, ea);

            // RmqConnectionProvider
            _rmqConnectionProvider.ReceivedStatus += (sender, e) => 
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: Status received");
                sb.AppendLine("=======================");
                //string message = JsonConvert.SerializeObject(e.Status, Formatting.Indented);
                string message = e.Status.SerializeToJson(true);
                sb.AppendLine(message);
                sb.AppendLine("=======================");

                _mainView.ReceiveBoxAppendLine(sb.ToString());
            };

            _rmqConnectionProvider.ReceivedDirectResponse += (sender, e) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: DirectResponse received");
                sb.AppendLine("=======================");
                //string message = JsonConvert.SerializeObject(e.DirectResponse, Formatting.Indented);
                string message = e.DirectResponse.SerializeToJson(true);
                sb.AppendLine(message);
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
                //string message = JsonConvert.SerializeObject(e.PeriodicData, Formatting.Indented);
                string message = e.PeriodicData.SerializeToJson(true);
                sb.AppendLine(message);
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
                //string message = JsonConvert.SerializeObject(e.SubscribeResponse, Formatting.Indented);
                string message = e.SubscribeResponse.SerializeToJson(true);
                sb.AppendLine(message);
                sb.AppendLine("=======================");

                _mainView.ReceiveBoxAppendLine(sb.ToString());
            };

            _rmqConnectionProvider.ReceivedUnsubscribeResponse += (sender, e) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("RMQ: UnsubscribeResponse received");
                sb.AppendLine("=======================");
                //string message = JsonConvert.SerializeObject(e.UnsubscribeResponse, Formatting.Indented);
                string message = e.UnsubscribeResponse.SerializeToJson(true);
                sb.AppendLine(message);
                sb.AppendLine("=======================");

                _mainView.ReceiveBoxAppendLine(sb.ToString());
            };
        }

        private async Task PrintWaitingMessageAsync(object sender, ConnectEventArgs ea)
        {
            while (true)
            {
                await Task.Delay(500);
                //Thread.Sleep(500); // Not working, otherwise this function would be synchronous.
                lock (_keepWaitingLock)
                {
                    if (_keepWaiting == false)
                    {
                        _keepWaiting = true;
                        break; // Leave the while loop
                    }
                }
                _mainView.ReceiveBoxAppendLine($"Trying to connect ...");
                //_mainView.OutputBoxAppendLine($"Trying to connect ... from {Thread.CurrentThread.ManagedThreadId}"); // Executed by the UI thread!
            }
        }

        private async Task EstablishConnectionAsync(object sender, ConnectEventArgs ea)
        {
            await Task.Run(() =>
            {
                _mainView.SetConnectDisconnectButtonsEnable(false, false);
                _rmqConnectionProvider.SetParameters(ea.HostName,
                                                     ea.UserName,
                                                     ea.Password,
                                                     ea.VirtualHost,
                                                     ea.ExchangeName,
                                                     ea.SessionId);

                try
                {
                    _rmqConnectionProvider.Connect();
                    _mainView.ReceiveBoxAppendLine($"RMQ: Connection established. Declared queue \"{_rmqConnectionProvider.SessionId}\" with bindings.");
                    _mainView.SetConnectDisconnectButtonsEnable(false, true);
                }
                catch (Exception ex)
                {
                    _mainView.ReceiveBoxAppendLine($"RMQ: Error occurred. Error message:");
                    _mainView.ReceiveBoxAppendLine(ex.Message);
                    _mainView.SetConnectDisconnectButtonsEnable(true, false);
                    _rmqConnectionProvider.Disconnect();
                }

                lock (_keepWaitingLock)
                {
                    _keepWaiting = false;
                }
            });
        }
    }
}
