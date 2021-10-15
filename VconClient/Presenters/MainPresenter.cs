using System;
using System.Text;
using System.Threading.Tasks;
using VconClient.Views;
using VconClient.Providers;
using System.Reflection;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.VconEventArgs;
using System.Threading;
using RabbitMQ.Client.Exceptions;
using VthlLibrary.Vcon.Messages.Nested;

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

            _mainView.ReceiveBoxAppend(sb.ToString());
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
                ControlAndStatusRequest controlAndStatusRequest = new ControlAndStatusRequest(true, true, 1234);
                _mainView.SendBoxSetText(controlAndStatusRequest.SerializeToJson(true));
            };

            _mainView.LoadUnsubscribeButtonClicked += (_, _) =>
            {
                UnsubscribeRequest unsubscribeRequest = new UnsubscribeRequest(1);
                _mainView.SendBoxSetText(unsubscribeRequest.SerializeToJson(true));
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
                    ObjectSubcribeAccess objectSubcribeAccess = new ObjectSubcribeAccess(request.ToObjectAccess(), 500);
                    ObjectSubscribeRequest objectSubscribeRequest = new ObjectSubscribeRequest(objectSubcribeAccess);
                 
                    _mainView.SendBoxSetText(objectSubscribeRequest.SerializeToJson(true));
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
                    ObjectRequest objectRequest = new ObjectRequest(request.ToObjectAccess());
                    _mainView.SendBoxSetText(objectRequest.SerializeToJson(true));
                }
            };

            // RmqConnectionProvider
            _rmqConnectionProvider.SentMessage += (sender, ea) =>
            {
                if (ea.MyType == typeof(ControlAndStatusRequest) || ea.MyType == typeof(ObjectSubscribeRequest) || ea.MyType == typeof(UnsubscribeRequest))
                {
                    _mainView.ReceiveBoxAppendLine(ea.MyString);
                }
                else if (ea.MyType == typeof(ObjectRequest))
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

            _rmqConnectionProvider.VconMessageReceived += (sender, ea) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine($"RMQ: {ea.VconMessage.Header.Type} received");
                sb.AppendLine("=======================");
                sb.AppendLine(ea.VconMessage.SerializeToJson(true));
                sb.AppendLine("=======================");

                Type messageType = ea.VconMessage.GetType();
                if(messageType == typeof(ControlAndStatusResponse) ||
                   messageType == typeof(SubscribeResponse) ||
                   messageType == typeof(UnsubscribeResponse)
                )
                {
                    _mainView.ReceiveBoxAppend(sb.ToString());
                }
                else if(messageType == typeof(ObjectResponse))
                {
                    ObjectResponse objectResponse = (ObjectResponse)ea.VconMessage;
                    sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(objectResponse.ObjectData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {objectResponse.ObjectData.ObjectAccess.Data}");
                    sb.AppendLine("=======================");
                    _mainView.ReceiveDataBoxAppend(sb.ToString());
                }
                else if (messageType == typeof(SubscriptionDataAsync))
                {
                    SubscriptionDataAsync subscriptionDataAsync = (SubscriptionDataAsync)ea.VconMessage;
                    foreach (var item in subscriptionDataAsync.ObjectDataPlusSubscriptionIdList)
                    {
                        sb.AppendLine($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {item.ObjectAccess.Data}");
                    }
                    sb.AppendLine("=======================");
                    _mainView.ReceiveDataBoxAppend(sb.ToString());
                }
                else
                {
                    throw new Exception();
                }
            };

            //_rmqConnectionProvider.ReceivedControlAndStatusResponse += (sender, e) => 
            //{
            //    StringBuilder sb = new StringBuilder();

            //    sb.AppendLine("RMQ: Status received");
            //    sb.AppendLine("=======================");
            //    sb.AppendLine(e.ControlAndStatusResponse.SerializeToJson(true));
            //    sb.AppendLine("=======================");

            //    _mainView.ReceiveBoxAppendLine(sb.ToString());
            //};

            //_rmqConnectionProvider.ReceivedObjectResponse += (sender, e) =>
            //{
            //    StringBuilder sb = new StringBuilder();

            //    sb.AppendLine("RMQ: DirectResponse received");
            //    sb.AppendLine("=======================");
            //    sb.AppendLine(e.ObjectResponse.SerializeToJson(true));
            //    sb.AppendLine("====== Timing ======");

            //    sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(e.ObjectResponse.ObjectData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {e.ObjectResponse.ObjectData.ObjectAccess.Data}");

            //    sb.AppendLine("=======================");

            //    _mainView.ReceiveDataBoxAppendLine(sb.ToString());
            //};

            //_rmqConnectionProvider.ReceivedSubscriptionDataAsync += (sender, e) =>
            //{
            //    StringBuilder sb = new StringBuilder();

            //    sb.AppendLine("RMQ: PeriodicData received");
            //    sb.AppendLine("=======================");
            //    sb.AppendLine(e.SubscriptionDataAsync.SerializeToJson(true));
            //    sb.AppendLine("====== Timing ======");     

            //    foreach (var item in e.SubscriptionDataAsync.ObjectDataPlusSubscriptionIdList)
            //    {
            //        sb.AppendLine($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {item.ObjectAccess.Data}");
            //    }
            //    sb.AppendLine("=======================");

            //    _mainView.ReceiveDataBoxAppendLine(sb.ToString());
            //};

            //_rmqConnectionProvider.ReceivedSubscribeResponse += (sender, e) =>
            //{
            //    StringBuilder sb = new StringBuilder();

            //    sb.AppendLine("RMQ: SubscribeResponse received");
            //    sb.AppendLine("=======================");
            //    sb.AppendLine(e.SubscribeResponse.SerializeToJson(true));
            //    sb.AppendLine("=======================");

            //    _mainView.ReceiveBoxAppendLine(sb.ToString());
            //};

            //_rmqConnectionProvider.ReceivedUnsubscribeResponse += (sender, e) =>
            //{
            //    StringBuilder sb = new StringBuilder();

            //    sb.AppendLine("RMQ: UnsubscribeResponse received");
            //    sb.AppendLine("=======================");
            //    sb.AppendLine(e.UnsubscribeResponse.SerializeToJson(true));
            //    sb.AppendLine("=======================");

            //    _mainView.ReceiveBoxAppendLine(sb.ToString());
            //};

            // RmqCredentialsPresenter
            _rmqCredentialsPresenter.RmqConnectionParametersAvailable += async (sender, ea) => await EstablishConnectionAsync(sender, ea);
        }

        private async Task EstablishConnectionAsync(object sender, ConnectEventArgs ea)
        {
            CancellationTokenSource cts = new CancellationTokenSource(); // CancellationTokenSource is thread-safe!

            Task SetUpConnection = Task.Run(() =>
            {
                try
                {
                    _mainView.SetConnectDisconnectButtonsEnable(false, false);
                    _rmqConnectionProvider.Connect(ea.HostName, ea.UserName, ea.Password, ea.SessionId);
                    _mainView.ReceiveBoxAppendLine($"RMQ: Connection established. Declared queue \"{_rmqConnectionProvider.QueueName}\" with bindings.");
                    _mainView.SetConnectDisconnectButtonsEnable(false, true);
                }
                catch (BrokerUnreachableException ex)
                {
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
