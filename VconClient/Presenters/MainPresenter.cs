using RabbitMQ.Client.Exceptions;
using System.Reflection;
using System.Text;
using VconClient.Providers;
using VconClient.Views;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;

namespace VconClient.Presenters
{
    public class MainPresenter : IMainPresenter
    {
        private IMainView _mainView;
        private IInfoPresenter _infoPresenter;
        private IRmqCredentialsPresenter _rmqCredentialsPresenter;
        private IVconClientRmqProvider _vconClientRmqProvider;
        private VconMessageLoader _vconMessageLoader;

        public MainPresenter(IMainView mainView, IInfoPresenter infoPresenter, IRmqCredentialsPresenter rmqCredentialsPresenter, IVconClientRmqProvider vconClientRmqProvider)
        {
            _mainView = mainView;
            _infoPresenter = infoPresenter;
            _rmqCredentialsPresenter = rmqCredentialsPresenter;
            _vconClientRmqProvider = vconClientRmqProvider;
            _vconMessageLoader = new VconMessageLoader();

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

            _mainView.ReceiveBoxAppendThreadSafe(sb.ToString());
        }

        private void SubscribeToEvents()
        {
            // Main View
            _mainView.InfoButtonClicked += (_, _) => _infoPresenter.ShowView();

            _mainView.ClearReceiveBoxButtonClicked += (_, _) =>
            {
                _mainView.ReceiveBoxClearThreadSafe();
                _mainView.ReceiveDataBoxClearThreadSafe();
            };

            _mainView.ClearSendBoxButtonClicked += (_, _) => _mainView.SendBoxClearThreadSafe();

            _mainView.ConnectButtonClicked += (_, _) => _rmqCredentialsPresenter.ShowView(_vconClientRmqProvider.HostName,
                                                                                                _vconClientRmqProvider.UserName,
                                                                                                _vconClientRmqProvider.Password,
                                                                                                _vconClientRmqProvider.SessionId);

            _mainView.DisonnectButtonClicked += (_, _) =>
            {
                _vconClientRmqProvider.Disconnect();
                _mainView.SetConnectDisconnectButtonsEnable(true, false);
                _mainView.ReceiveBoxAppendLineThreadSafe("RMQ: Disconnected.");
            };

            _mainView.SendButtonClicked += (_, _) => _vconClientRmqProvider.Send(_mainView.SendContent);

            /* Load Begin */

            _mainView.LoadControlAndStatusRequestButtonClicked += (_, _) => _mainView.SendBoxSetTextThreadSafe(_vconMessageLoader.GetControlAndStatusRequest().SerializeToJson(true));

            _mainView.LoadObjectRequestButtonClicked += (_, _) =>
            {
                ObjectRequest objectRequest = _vconMessageLoader.GetObjectRequest(_mainView.InputContent);
                if (objectRequest is null)
                {
                    _mainView.SendBoxSetTextThreadSafe("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetTextThreadSafe(objectRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadObjectSubscribeRequestButtonClicked += (_, _) =>
            {
                ObjectSubscribeRequest objectSubscribeRequest = _vconMessageLoader.GetObjectSubscribeRequest(_mainView.InputContent);
                if (objectSubscribeRequest is null)
                {
                    _mainView.SendBoxSetTextThreadSafe("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetTextThreadSafe(objectSubscribeRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadBitRequestButtonClicked += (_, _) =>
            {
                BitRequest bitRequest = _vconMessageLoader.GetBitRequest(_mainView.InputContent);
                if (bitRequest is null)
                {
                    _mainView.SendBoxSetTextThreadSafe("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetTextThreadSafe(bitRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadBitSubscribeRequestButtonClicked += (_, _) =>
            {
                BitSubscribeRequest bitSubscribeRequest = _vconMessageLoader.GetBitSubscribeRequest(_mainView.InputContent);
                if (bitSubscribeRequest is null)
                {
                    _mainView.SendBoxSetTextThreadSafe("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetTextThreadSafe(bitSubscribeRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadUnsubscribeRequestButtonClicked += (_, _) => _mainView.SendBoxSetTextThreadSafe(_vconMessageLoader.GetUnsubscribeRequest().SerializeToJson(true));
            _mainView.LoadMeasurementRequestButtonClicked += (_, _) => _mainView.SendBoxSetTextThreadSafe(_vconMessageLoader.GetMeasurementRequest().SerializeToJson(true));

            /* Load End */

            // RmqConnectionProvider
            _vconClientRmqProvider.VconMessageSent += (_, ea) =>
            {
                switch (ea.ParsingResult)
                {
                    case ParsingResult.ValidVconMessage:
                        _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: {ea.VconMessage.Header.Type} sent.");
                        break;
                    case ParsingResult.JsonSyntaxError:
                        _mainView.ReceiveBoxAppendLineThreadSafe("No valid JSON.");
                        break;
                    case ParsingResult.VconMessageSyntaxError:
                        _mainView.ReceiveBoxAppendLineThreadSafe("No valid VCON message.");
                        break;
                    default:
                        throw new ArgumentException("ParsingResult has invalid value.");
                }
            };

            _vconClientRmqProvider.NoRouteEvent += (_, ea) =>
            {
                _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: VCON unreachable! Error \"NoRoute\" for routing key {ea.VconMessage.GetRountingKeyForSending()}.");
            };

            _vconClientRmqProvider.ShutdownEvent += (_, ea) =>
            {
                _mainView.SetConnectDisconnectButtonsEnable(true, false);

                switch (ea.Initiator)
                {
                    case RabbitMQ.Client.ShutdownInitiator.Application:
                        break;
                    case RabbitMQ.Client.ShutdownInitiator.Library:
                        _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: RabbitMQ Client Library terminated connection!");
                        break;
                    case RabbitMQ.Client.ShutdownInitiator.Peer:
                        _vconClientRmqProvider.Disconnect();
                        _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: Remote AMQP peer terminated connection!");
                        break;
                    default:
                        break;
                }
            };

            _vconClientRmqProvider.VconMessageReceived += (_, ea) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine($"RMQ: {ea.VconMessage.Header.Type} received");
                sb.AppendLine("=======================");
                sb.AppendLine(ea.VconMessage.SerializeToJson(true));
                sb.AppendLine("=======================");

                IVconMessage vconMessage = ea.VconMessage;

                if (vconMessage is ControlAndStatusResponse ||
                   vconMessage is SubscribeResponse ||
                   vconMessage is UnsubscribeResponse ||
                   vconMessage is MeasurementResponse)
                {
                    _mainView.ReceiveBoxAppendThreadSafe(sb.ToString());
                }
                else if (vconMessage is ObjectResponse objectResponse)
                {
                    sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(objectResponse.ObjectData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {objectResponse.ObjectData.ObjectAccess.Data}");
                    sb.AppendLine("=======================");
                    _mainView.ReceiveDataBoxAppendThreadSafe(sb.ToString());
                }
                else if (vconMessage is BitResponse bitResponse)
                {
                    sb.Append($"Timestamp: {DateTime.FromFileTimeUtc(bitResponse.BitData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / ReadResult = [");
                    foreach (var value in bitResponse.BitData.BitAccess.ReadResult)
                    {
                        sb.Append($" {value}");
                    }
                    sb.AppendLine(" ]");
                    sb.AppendLine("=======================");
                    _mainView.ReceiveDataBoxAppendThreadSafe(sb.ToString());
                }
                else if (vconMessage is SubscriptionDataAsync subscriptionDataAsync)
                {
                    foreach (var item in subscriptionDataAsync.ObjectDataPlusSubscriptionIdList)
                    {
                        sb.AppendLine($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {item.ObjectAccess.Data}");
                    }

                    foreach (var item in subscriptionDataAsync.BitDataPlusSubscriptionIdList)
                    {
                        sb.Append($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / ReadResult = [");
                        foreach (var value in item.BitAccess.ReadResult)
                        {
                            sb.Append($" {value}");
                        }
                        sb.AppendLine(" ]");
                    }
                    sb.AppendLine("=======================");
                    _mainView.ReceiveDataBoxAppendThreadSafe(sb.ToString());
                }
                else if (vconMessage is MeasurementDataAsync measurementDataAsync)
                {
                    sb.AppendLine($"MeasurmentId: {measurementDataAsync.MeasurementId}");
                    foreach (var item in measurementDataAsync.ObjectDataList)
                    {
                        sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {item.ObjectAccess.Data}");
                    }

                    foreach (var item in measurementDataAsync.BitDataList)
                    {
                        sb.Append($"Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / ReadResult = [");
                        foreach (var value in item.BitAccess.ReadResult)
                        {
                            sb.Append($" {value}");
                        }
                        sb.AppendLine(" ]");
                    }

                    _mainView.ReceiveDataBoxAppendThreadSafe(sb.ToString());
                }
                else
                {
                    throw new Exception();
                }
            };

            _vconClientRmqProvider.ChannelOrConnectionException += (sender, ea) =>
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("!!!!!!!!!!!");
                sb.AppendLine("Exception occured in a callback invoked by the channel or connection!");
                sb.AppendLine("Sender:");
                sb.AppendLine(sender.ToString());
                sb.AppendLine("Exception Message:");
                sb.AppendLine(ea.Exception.Message);
                sb.AppendLine("Full Exception:");
                sb.AppendLine(ea.Exception.ToString());
                sb.AppendLine("!!!!!!!!!!!");

                _mainView.ReceiveBoxAppendThreadSafe(sb.ToString());
            };

            // RmqCredentialsPresenter
            _rmqCredentialsPresenter.RmqParametersAvailable += async (_, ea) => await EstablishConnectionAsync(ea);
        }

        private async Task EstablishConnectionAsync(RmqParamsAvailableEventArgs ea)
        {
            CancellationTokenSource cts = new CancellationTokenSource(); // CancellationTokenSource is thread-safe!

            Task SetUpConnection = Task.Run(() =>
            {
                try
                {
                    _mainView.SetConnectDisconnectButtonsEnable(false, false);
                    _vconClientRmqProvider.Connect(ea.HostName, ea.UserName, ea.Password, ea.SessionOrListenerId);
                    _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: Connection established. Declared queue \"{_vconClientRmqProvider.QueueName}\" with bindings.");
                    _mainView.SetConnectDisconnectButtonsEnable(false, true);
                }
                catch (BrokerUnreachableException ex)
                {
                    _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: Error occurred while connecting:");
                    _mainView.ReceiveBoxAppendLineThreadSafe(ex.Message);
                    _mainView.SetConnectDisconnectButtonsEnable(true, false);
                    _vconClientRmqProvider.Disconnect();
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
                        _mainView.ReceiveBoxAppendLineThreadSafe($"RMQ: Trying to connect ...");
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
