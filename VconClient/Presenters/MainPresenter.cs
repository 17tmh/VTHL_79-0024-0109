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

            /* Load Begin */

            _mainView.LoadControlAndStatusRequestButtonClicked += (_, _) => _mainView.SendBoxSetText(_vconMessageLoader.GetControlAndStatusRequest().SerializeToJson(true));
            
            _mainView.LoadObjectRequestButtonClicked += (_, ea) =>
            {
                ObjectRequest objectRequest = _vconMessageLoader.GetObjectRequest(ea.StringInput);
                if(objectRequest is null)
                {
                    _mainView.SendBoxSetText("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetText(objectRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadObjectSubscribeRequestButtonClicked += (_, ea) =>
            {
                ObjectSubscribeRequest objectSubscribeRequest = _vconMessageLoader.GetObjectSubscribeRequest(ea.StringInput);
                if (objectSubscribeRequest is null)
                {
                    _mainView.SendBoxSetText("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetText(objectSubscribeRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadBitRequestButtonClicked += (_, ea) =>
            {
                BitRequest bitRequest= _vconMessageLoader.GetBitRequest(ea.StringInput);
                if (bitRequest is null)
                {
                    _mainView.SendBoxSetText("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetText(bitRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadBitSubscribeRequestButtonClicked += (_, ea) =>
            {
                BitSubscribeRequest bitSubscribeRequest = _vconMessageLoader.GetBitSubscribeRequest(ea.StringInput);
                if (bitSubscribeRequest is null)
                {
                    _mainView.SendBoxSetText("Invalid input, try again.");
                }
                else
                {
                    _mainView.SendBoxSetText(bitSubscribeRequest.SerializeToJson(true));
                }
            };
            _mainView.LoadUnsubscribeRequestButtonClicked += (_, _) => _mainView.SendBoxSetText(_vconMessageLoader.GetUnsubscribeRequest().SerializeToJson(true));
            _mainView.LoadMeasurementRequestButtonClicked += (_, _) => _mainView.SendBoxSetText(_vconMessageLoader.GetMeasurementRequest().SerializeToJson(true));

            /* Load End */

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
                        throw new ArgumentException("ParsingResult has invalid value.");
                }
            };

            _vconClientRmqProvider.NoRouteEvent += (_, ea) =>
            {
                _mainView.ReceiveBoxAppendLine($"RMQ: VCON unreachable! Error \"NoRoute\" for routing key {ea.VconMessage.GetRountingKeyForSending()}.");
            };

            _vconClientRmqProvider.ShutdownEvent += (_, ea) =>
            {
                _mainView.SetConnectDisconnectButtonsEnable(true, false);

                switch (ea.Initiator)
                {
                    case RabbitMQ.Client.ShutdownInitiator.Application:
                        break;
                    case RabbitMQ.Client.ShutdownInitiator.Library:
                        _mainView.ReceiveBoxAppendLine($"RMQ: RabbitMQ Client Library terminated connection!");
                        break;
                    case RabbitMQ.Client.ShutdownInitiator.Peer:
                        _vconClientRmqProvider.Disconnect();
                        _mainView.ReceiveBoxAppendLine($"RMQ: Remote AMQP peer terminated connection!");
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

                if(vconMessage is ControlAndStatusResponse ||
                   vconMessage is SubscribeResponse ||
                   vconMessage is UnsubscribeResponse ||
                   vconMessage is MeasurementResponse)
                {
                    _mainView.ReceiveBoxAppend(sb.ToString());
                }
                else if(vconMessage is ObjectResponse objectResponse)
                {
                    sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(objectResponse.ObjectData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {objectResponse.ObjectData.ObjectAccess.Data}");
                    sb.AppendLine("=======================");
                    _mainView.ReceiveDataBoxAppend(sb.ToString());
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
                    _mainView.ReceiveDataBoxAppend(sb.ToString());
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
                    _mainView.ReceiveDataBoxAppend(sb.ToString());
                }
                else if (vconMessage is MeasurementDataAsync measurementDataAsync)
                {
                    throw new NotImplementedException();
                }
                else
                {
                    throw new Exception();
                }

                //Type messageType = ea.VconMessage.GetType();
                //if (messageType == typeof(ControlAndStatusResponse) ||
                //   messageType == typeof(SubscribeResponse) ||
                //   messageType == typeof(UnsubscribeResponse) ||
                //   messageType == typeof(MeasurementResponse)
                //)
                //{
                //    _mainView.ReceiveBoxAppend(sb.ToString());
                //}
                //else if (messageType == typeof(ObjectResponse))
                //{
                //    ObjectResponse objectResponse = (ObjectResponse)ea.VconMessage;
                //    sb.AppendLine($"Timestamp: {DateTime.FromFileTimeUtc(objectResponse.ObjectData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {objectResponse.ObjectData.ObjectAccess.Data}");
                //    sb.AppendLine("=======================");
                //    _mainView.ReceiveDataBoxAppend(sb.ToString());
                //}
                //else if (messageType == typeof(BitResponse))
                //{
                //    BitResponse bitResponse = (BitResponse)ea.VconMessage;
                //    sb.Append($"Timestamp: {DateTime.FromFileTimeUtc(bitResponse.BitData.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / ReadResult = [");
                //    foreach (var value in bitResponse.BitData.BitAccess.ReadResult)
                //    {
                //        sb.Append($" {value}");
                //    }
                //    sb.AppendLine(" ]");
                //    sb.AppendLine("=======================");
                //    _mainView.ReceiveDataBoxAppend(sb.ToString());
                //}
                //else if (messageType == typeof(SubscriptionDataAsync))
                //{
                //    SubscriptionDataAsync subscriptionDataAsync = (SubscriptionDataAsync)ea.VconMessage;
                //    foreach (var item in subscriptionDataAsync.ObjectDataPlusSubscriptionIdList)
                //    {
                //        sb.AppendLine($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / Data: {item.ObjectAccess.Data}");
                //    }

                //    foreach (var item in subscriptionDataAsync.BitDataPlusSubscriptionIdList)
                //    {
                //        sb.Append($"SubscriptionId: {item.SubscriptionId} / Timestamp: {DateTime.FromFileTimeUtc(item.Timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff")} / ReadResult = [");
                //        foreach (var value in item.BitAccess.ReadResult)
                //        {
                //            sb.Append($" {value}");
                //        }
                //        sb.AppendLine(" ]");
                //    }
                //    sb.AppendLine("=======================");
                //    _mainView.ReceiveDataBoxAppend(sb.ToString());
                //}
                //else if (messageType == typeof(MeasurementDataAsync))
                //{
                //    throw new NotImplementedException();
                //}
                //else
                //{
                //    throw new Exception();
                //}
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

                _mainView.ReceiveBoxAppend(sb.ToString());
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
                        _mainView.ReceiveBoxAppendLine($"RMQ: Trying to connect ...");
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
