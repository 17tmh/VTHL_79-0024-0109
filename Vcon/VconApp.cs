using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Reflection;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;
using Vcon.Udp;
using Vcon.Rmq;
using Vcon.Properties;
using RabbitMQ.Client.Exceptions;
using System.Diagnostics;
using Vcon.Measurement;
using Vcon.Subscriptions;
using Vcon.ObjectRequestBitRequest;

namespace Vcon
{
    public class VconApp : IVconApp, IDisposable
    {
        private object _lockingObject = new object();

        private IUdpTransferHandler _udpTransferHandler;
        private IVconRmqProvider _rmqConnectionProvider;

        private SortedList<Int64, IVconEvent> _eventQueue;
        private Dictionary<string, SubscriptionManager> _subscriptionHandler;
        private Dictionary<string, MeasurementManager> _measurementHandler;

        public VconApp(IVconRmqProvider rmqConnectionProvider, IUdpTransferHandler udpTransferHandler)
        {
            _rmqConnectionProvider = rmqConnectionProvider;
            _udpTransferHandler = udpTransferHandler;

            _eventQueue = new SortedList<Int64, IVconEvent>();
            _subscriptionHandler = new Dictionary<string, SubscriptionManager>();
            _measurementHandler = new Dictionary<string, MeasurementManager>();
        }

        public void Init()
        {
            PrintWelcomeMessage();

            try
            {
                // UDP
                Log.Information("UDP: Setting up communication.");
                _udpTransferHandler.Init();
                Log.Information($"UDP: Local endpoint IP address is {_udpTransferHandler.VconIp}.");
                Log.Information($"UDP: Local endpoint port number is {_udpTransferHandler.VconPort}.");
                // RMQ
                Log.Information("RMQ: Connecting to RabbitQM / MessageBus.");
                _rmqConnectionProvider.Connect();
                Log.Information($"RMQ: Connection established. Declared queue \"{VconBase.VconQueueName}\" with bindings.");
                SubscribeToEvents();
                Log.Information($"VCON initialization done. VCON is ready.");
            }
            catch (BrokerUnreachableException ex)
            {
                Log.Error($"RMQ: Error occurred while connecting:");
                Log.Error(ex.Message);
                Environment.Exit(0);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void PrintWelcomeMessage()
        {
            Log.Information(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product);
            Log.Information($"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}");
            Log.Information($"HL_EL: {Resources.HlelNumber}");
            Log.Information($"{Resources.Authors}");
            Log.Information(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company);
            Log.Information(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright);
            Log.Information("####################################");
        }

        private void SubscribeToEvents()
        {
            _rmqConnectionProvider.VconMessageSent += (_, ea) => Log.Information($"RMQ: {ea.VconMessage.Header.Type} sent.");

            _rmqConnectionProvider.VconMessageReceived += (_, ea) =>
            {
                Log.Information($"RMQ: {ea.VconMessage.Header.Type} received.");

                if (ea.VconMessage is ControlAndStatusRequest controlAndStatusRequest)
                {
                    //string version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
                    //ControlAndStatusResponse controlAndStatusResponse = new ControlAndStatusResponse(controlAndStatusRequest.Header.SessionId, version, _subscriptionsList.GetSubscriptionIds());
                    //_rmqConnectionProvider.Send(controlAndStatusResponse);
                }
                else if (ea.VconMessage is ObjectRequest objectRequest)
                {
                    lock (_lockingObject)
                    {
                        ObjectRequestVconEvent objectRequestVconEvent = new ObjectRequestVconEvent(DateTime.Now.ToFileTime(), objectRequest);
                        _eventQueue.Add(objectRequestVconEvent.TimeKey, objectRequestVconEvent);
                    }
                }
                else if (ea.VconMessage is BitRequest bitRequest)
                {
                    lock (_lockingObject)
                    {
                        BitRequestVconEvent bitRequestVconEvent = new BitRequestVconEvent(DateTime.Now.ToFileTime(), bitRequest);
                        _eventQueue.Add(bitRequestVconEvent.TimeKey, bitRequestVconEvent);
                    }
                }
                else if (ea.VconMessage is ObjectSubscribeRequest objectSubscribeRequest)
                {
                    lock (_lockingObject)
                    {
                        if (_subscriptionHandler.TryGetValue(objectSubscribeRequest.Header.SessionId, out SubscriptionManager subscriptionManager) == false)
                        {
                            subscriptionManager = new SubscriptionManager(objectSubscribeRequest.Header.SessionId);
                            _subscriptionHandler.Add(subscriptionManager.SessionId, subscriptionManager);
                            _eventQueue.Add(subscriptionManager.NextSendSubscriptionDataAsyncVconEvent.TimeKey, subscriptionManager.NextSendSubscriptionDataAsyncVconEvent);
                        }
                        ObjectSubscription objectSubscription = subscriptionManager.AddObjectSubscription(objectSubscribeRequest);
                        _eventQueue.Add(objectSubscription.NextObjectSubscriptionVconEvent.TimeKey, objectSubscription.NextObjectSubscriptionVconEvent);

                        SubscribeResponse subscribeResponse = new SubscribeResponse(subscriptionManager.SessionId, true, "", objectSubscription.SubscriptionId);
                        _rmqConnectionProvider.Send(subscribeResponse);
                    }
                }
                else if (ea.VconMessage is BitSubscribeRequest bitSubscribeRequest)
                {
                    lock (_lockingObject)
                    {
                        if (_subscriptionHandler.TryGetValue(bitSubscribeRequest.Header.SessionId, out SubscriptionManager subscriptionManager) == false)
                        {
                            subscriptionManager = new SubscriptionManager(bitSubscribeRequest.Header.SessionId);
                            _subscriptionHandler.Add(subscriptionManager.SessionId, subscriptionManager);
                            _eventQueue.Add(subscriptionManager.NextSendSubscriptionDataAsyncVconEvent.TimeKey, subscriptionManager.NextSendSubscriptionDataAsyncVconEvent);
                        }
                        BitSubscription bitSubscription = subscriptionManager.AddBitSubscription(bitSubscribeRequest);
                        _eventQueue.Add(bitSubscription.NextBitSubscriptionVconEvent.TimeKey, bitSubscription.NextBitSubscriptionVconEvent);

                        SubscribeResponse subscribeResponse = new SubscribeResponse(subscriptionManager.SessionId, true, "", bitSubscription.SubscriptionId);
                        _rmqConnectionProvider.Send(subscribeResponse);
                    }
                }
                else if (ea.VconMessage is UnsubscribeRequest unsubscribeRequest)
                {
                    lock (_lockingObject)
                    {
                        if (_subscriptionHandler.TryGetValue(unsubscribeRequest.Header.SessionId, out SubscriptionManager subscriptionManager) == false)
                        {
                            _rmqConnectionProvider.Send(new UnsubscribeResponse(unsubscribeRequest.Header.SessionId, false, "No subcription found for this sessionId.", ""));
                        }
                        else
                        {
                            if (subscriptionManager.TryGetObjectSubscription(unsubscribeRequest.SubscriptionId, out ObjectSubscription objectSubscription))
                            {
                                _eventQueue.Remove(objectSubscription.NextObjectSubscriptionVconEvent.TimeKey);
                                _rmqConnectionProvider.Send(new UnsubscribeResponse(subscriptionManager.SessionId, true, "", objectSubscription.SubscriptionId));
                                subscriptionManager.RemoveObjectSubscription(objectSubscription.SubscriptionId);
                            }
                            else if (subscriptionManager.TryGetBitSubscription(unsubscribeRequest.SubscriptionId, out BitSubscription bitSubscription))
                            {
                                _eventQueue.Remove(bitSubscription.NextBitSubscriptionVconEvent.TimeKey);
                                _rmqConnectionProvider.Send(new UnsubscribeResponse(subscriptionManager.SessionId, true, "", bitSubscription.SubscriptionId));
                                subscriptionManager.RemoveBitSubscription(bitSubscription.SubscriptionId);
                            }
                            else
                            {
                                _rmqConnectionProvider.Send(new UnsubscribeResponse(unsubscribeRequest.Header.SessionId, false, "No subcription found for this subscriptionId.", ""));
                            }

                            if (subscriptionManager.NothingToManageAnyMore())
                            {
                                subscriptionManager.SetLastRoundSignal();
                                _subscriptionHandler.Remove(subscriptionManager.SessionId);
                            }
                        }
                    }
                }
                else if (ea.VconMessage is MeasurementRequest measurementRequest)
                {

                }
            };

            _rmqConnectionProvider.NoRouteErrorEvent += (sender, ea) =>
            {
                lock (_lockingObject)
                {
                    if (_subscriptionHandler.TryGetValue(ea.VconMessage.Header.SessionId, out SubscriptionManager subscriptionManager) == true)
                    {
                        Log.Warning($"RMQ: Session \"{ea.VconMessage.Header.SessionId}\" ended with existing subscriptions. Removing subscriptions.");

                        foreach (var subscriptionId in subscriptionManager.GetAllSubscriptionsIds())
                        {
                            if (subscriptionManager.TryGetObjectSubscription(subscriptionId, out ObjectSubscription objectSubscription))
                            {
                                bool result1 = _eventQueue.Remove(objectSubscription.NextObjectSubscriptionVconEvent.TimeKey);
                                Debug.Assert(result1);
                                subscriptionManager.RemoveObjectSubscription(objectSubscription.SubscriptionId);
                            }
                            else if (subscriptionManager.TryGetBitSubscription(subscriptionId, out BitSubscription bitSubscription))
                            {
                                bool result2 = _eventQueue.Remove(bitSubscription.NextBitSubscriptionVconEvent.TimeKey);
                                Debug.Assert(result2);
                                subscriptionManager.RemoveBitSubscription(bitSubscription.SubscriptionId);
                            }
                        }

                        Debug.Assert(subscriptionManager.NothingToManageAnyMore() == true);
                        bool result3 = _eventQueue.Remove(subscriptionManager.NextSendSubscriptionDataAsyncVconEvent.TimeKey);
                        Debug.Assert(result3);
                        bool result4 = _subscriptionHandler.Remove(subscriptionManager.SessionId);
                        Debug.Assert(result4);
                    }
                }
            };

            _rmqConnectionProvider.ShutdownEvent += (_, ea) =>
            {
                switch (ea.Initiator)
                {
                    case RabbitMQ.Client.ShutdownInitiator.Application:
                        break;
                    case RabbitMQ.Client.ShutdownInitiator.Library:
                        break;
                    case RabbitMQ.Client.ShutdownInitiator.Peer:
                        Log.Error($"RMQ: Remote peer terminated connection!");
                        break;
                    default:
                        break;
                }

                Environment.Exit(0);
            };
        }

        public void Run()
        {
            while (true)
            {
                lock (_lockingObject)
                {
                    while (_eventQueue.Count > 0 && _eventQueue.First().Key < DateTime.Now.ToFileTime())
                    {
                        IVconEvent vconEvent = _eventQueue.First().Value;
                        _eventQueue.Remove(vconEvent.TimeKey);

                        if (vconEvent is ObjectRequestVconEvent objectRequestVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            ObjectAccess responseObjectAccess = _udpTransferHandler.PerformObjectAccess(objectRequestVconEvent.ObjectRequest.ObjectAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            if (responseObjectAccess is not null)
                            {
                                ObjectResponse objectResponse = new ObjectResponse(objectRequestVconEvent.ObjectRequest.Header.SessionId, new ObjectData(responseObjectAccess, timestampEstimated));
                                _rmqConnectionProvider.Send(objectResponse);
                            }
                        }
                        else if (vconEvent is BitRequestVconEvent bitRequestVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            BitAccess responseBitAccess = _udpTransferHandler.PerformBitAccess(bitRequestVconEvent.BitRequest.BitAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            BitResponse bitResponse = new BitResponse(bitRequestVconEvent.BitRequest.Header.SessionId, new BitData(responseBitAccess, timestampEstimated));
                            _rmqConnectionProvider.Send(bitResponse);
                        }
                        else if (vconEvent is OjbectSubscriptionVconEvent ojbectSubscriptionVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            ObjectAccess responseObjectAccess = _udpTransferHandler.PerformObjectAccess(ojbectSubscriptionVconEvent.MyCreator.ObjectAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            if (responseObjectAccess is not null)
                            {
                                ojbectSubscriptionVconEvent.MyCreator.MyManager.AddObjectDataPlusSubscriptionId(new ObjectDataPlusSubscriptionId(responseObjectAccess, timestampEstimated, ojbectSubscriptionVconEvent.MyCreator.SubscriptionId));
                            }
                            ojbectSubscriptionVconEvent.MyCreator.UpdateNextObjectSubscriptionVconEvent();
                            _eventQueue.Add(ojbectSubscriptionVconEvent.MyCreator.NextObjectSubscriptionVconEvent.TimeKey, ojbectSubscriptionVconEvent.MyCreator.NextObjectSubscriptionVconEvent);
                        }
                        else if (vconEvent is BitSubscriptionVconEvent bitSubscriptionVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            BitAccess responseBitAcess = _udpTransferHandler.PerformBitAccess(bitSubscriptionVconEvent.MyCreator.BitAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            bitSubscriptionVconEvent.MyCreator.MyManager.AddBitDataPlusSubscriptionId(new BitDataPlusSubscriptionId(responseBitAcess, timestampEstimated, bitSubscriptionVconEvent.MyCreator.SubscriptionId));
                            bitSubscriptionVconEvent.MyCreator.UpdateNextBitSubscriptionVconEvent();
                            _eventQueue.Add(bitSubscriptionVconEvent.MyCreator.NextBitSubscriptionVconEvent.TimeKey, bitSubscriptionVconEvent.MyCreator.NextBitSubscriptionVconEvent);
                        }
                        else if (vconEvent is SendSubscriptionDataAsyncVconEvent sendSubscriptionDataAsyncVconEvent)
                        {
                            // Send cloned object in task!
                            SubscriptionDataAsync clonedSubscriptionDataAsync = (SubscriptionDataAsync)sendSubscriptionDataAsyncVconEvent.SubscriptionManager.GetSubscriptionDataAsyncMessage().Clone();
                            Task.Run(() =>
                            {
                                lock (_lockingObject)
                                {
                                    _rmqConnectionProvider.Send(clonedSubscriptionDataAsync);
                                }
                            });

                            sendSubscriptionDataAsyncVconEvent.SubscriptionManager.ClearSubscriptionDataLists();

                            if (sendSubscriptionDataAsyncVconEvent.SubscriptionManager.LastRoundSignal == false)
                            {
                                sendSubscriptionDataAsyncVconEvent.SubscriptionManager.UpdateNextSendSubscriptionDataAsyncVconEvent();
                                _eventQueue.Add(sendSubscriptionDataAsyncVconEvent.SubscriptionManager.NextSendSubscriptionDataAsyncVconEvent.TimeKey, sendSubscriptionDataAsyncVconEvent.SubscriptionManager.NextSendSubscriptionDataAsyncVconEvent);
                            }
                        }
                    }
                }
                Thread.Sleep(1);
            }
        }

        public void Dispose()
        {
            _rmqConnectionProvider?.Dispose();
            _udpTransferHandler?.Dispose();
        }


    }
}
