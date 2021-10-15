using System;
using System.Text;
using System.Threading.Tasks;
using VconClient.Views;
using VconClient.Providers;
using System.Reflection;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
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
        IVconClientRmqProvider _vconClientRmqProvider;

        public MainPresenter(IMainView mainView, IInfoPresenter infoPresenter, IRmqCredentialsPresenter rmqCredentialsPresenter, IVconClientRmqProvider vconClientRmqProvider)
        {
            _mainView = mainView;
            _infoPresenter = infoPresenter;
            _rmqCredentialsPresenter = rmqCredentialsPresenter;
            _vconClientRmqProvider = vconClientRmqProvider;

            SubscribeToEvents();
            PrintWelcomeMessage();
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

            _mainView.ReceiveBoxAppend(sb.ToString());
        }

        private void SubscribeToEvents()
        {
            // Main View
            _mainView.InfoButtonClicked += (_, _) => _infoPresenter.ShowView();

            _mainView.ClearReceiveBoxButtonClicked += (_, _) =>
            {
                _mainView.ReceiveBoxClear();
                _mainView.ReceiveDataBoxClear();
            };

            _mainView.ClearSendBoxButtonClicked += (_, _) => _mainView.SendBoxClear();

            _mainView.ConnectButtonClicked += (_, _) => _rmqCredentialsPresenter.ShowView(_vconClientRmqProvider.HostName,
                                                                                                _vconClientRmqProvider.UserName,
                                                                                                _vconClientRmqProvider.Password,
                                                                                                _vconClientRmqProvider.SessionId);

            _mainView.DisonnectButtonClicked += (_, _) =>
            {
                _vconClientRmqProvider.Disconnect();
                _mainView.SetConnectDisconnectButtonsEnable(true, false);
                _mainView.ReceiveBoxAppendLine("RMQ: Disconnected.");
            };

            _mainView.SendButtonClicked += (_, ea) => _vconClientRmqProvider.Send(ea.StringInput);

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
                ObjDirRequest request = ObjDirRequest.TryBuildFromString(ea.StringInput);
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
                ObjDirRequest request = ObjDirRequest.TryBuildFromString(ea.StringInput);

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
            _vconClientRmqProvider.VconMessageSent += (_, ea) =>
            {
                switch (ea.ParsingResult)
                {
                    case ParsingResult.ValidVconMessage:
                        _mainView.ReceiveBoxAppendLine($"RMQ: {ea.VconMessage.Header.Type} sent.");
                        break;
                    case ParsingResult.JsonSyntaxError:
                        _mainView.ReceiveBoxAppendLine("No valid JSON.");
                        break;
                    case ParsingResult.VconMessageSyntaxError:
                        _mainView.ReceiveBoxAppendLine("No valid VCON message.");
                        break;
                    default:
                        throw new Exception();
                }
            };

            _vconClientRmqProvider.NoRouteErrorEvent += (_, ea) =>
            {
                _mainView.ReceiveBoxAppendLine($"RMQ: VCON unreachable! Error \"NO_ROUTE\" for routing key {ea.VconMessage.GetRountingKeyForSending()}.");
            };

            _vconClientRmqProvider.ShutdownEvent += (_, ea) =>
            {
                if (ea.Initiator == RabbitMQ.Client.ShutdownInitiator.Peer)
                {
                    _mainView.ReceiveBoxAppendLine($"RMQ: Remote peer terminated connection!");
                    _vconClientRmqProvider.Disconnect();
                    _mainView.SetConnectDisconnectButtonsEnable(true, false);
                }
            };

            _vconClientRmqProvider.VconMessageReceived += (_, ea) =>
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

            // RmqCredentialsPresenter
            _rmqCredentialsPresenter.RmqConnectionParametersAvailable += async (_, ea) => await EstablishConnectionAsync(ea);
        }

        private async Task EstablishConnectionAsync(RmqParamsAvailableEventArgs ea)
        {
            CancellationTokenSource cts = new CancellationTokenSource(); // CancellationTokenSource is thread-safe!

            Task SetUpConnection = Task.Run(() =>
            {
                try
                {
                    _mainView.SetConnectDisconnectButtonsEnable(false, false);
                    _vconClientRmqProvider.Connect(ea.HostName, ea.UserName, ea.Password, ea.SessionId);
                    _mainView.ReceiveBoxAppendLine($"RMQ: Connection established. Declared queue \"{_vconClientRmqProvider.QueueName}\" with bindings.");
                    _mainView.SetConnectDisconnectButtonsEnable(false, true);
                }
                catch (BrokerUnreachableException ex)
                {
                    _mainView.ReceiveBoxAppendLine($"RMQ: Error occurred while connecting:");
                    _mainView.ReceiveBoxAppendLine(ex.Message);
                    _mainView.SetConnectDisconnectButtonsEnable(true, false);
                    _vconClientRmqProvider.Disconnect();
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
