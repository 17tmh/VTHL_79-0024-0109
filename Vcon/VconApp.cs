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
using Vcon.VconEvents;

namespace Vcon
{
    public class VconApp : IVconApp, IDisposable
    {
        object _lockingObject = new object();

        IUdpTransferHandler _udpTransferHandler;
        IVconRmqProvider _rmqConnectionProvider;

        SortedList<Int64, IVconEvent> _eventQueue;
        Dictionary<string, SubscriptionManager> _subscriptionHandler;


        ISubscriptionsList _subscriptionsList;
        SortedList<Int64, Subscription> _udpTransferList;
        ConcurrentQueue<ObjectAcessAndSubscription> _cq;
        Dictionary<string, List<ObjectAcessAndSubscription>> _periodicDataList;
        Dictionary<string, Timer> _timers;

        public VconApp(IVconRmqProvider rmqConnectionProvider, IUdpTransferHandler udpTransferHandler)
        {
            _rmqConnectionProvider = rmqConnectionProvider;
            _eventQueue = new SortedList<Int64, IVconEvent>();
            _subscriptionHandler = new Dictionary<string, SubscriptionManager>();



            _udpTransferHandler = udpTransferHandler;

            _subscriptionsList = new SubscriptionsList();
            _udpTransferList = new SortedList<Int64, Subscription>();
            _cq = new ConcurrentQueue<ObjectAcessAndSubscription>();
            _periodicDataList = new Dictionary<string, List<ObjectAcessAndSubscription>>();
            _timers = new Dictionary<string, Timer>();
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
                    string version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
                    ControlAndStatusResponse controlAndStatusResponse = new ControlAndStatusResponse(controlAndStatusRequest.Header.SessionId, version, _subscriptionsList.GetSubscriptionIds());
                    _rmqConnectionProvider.Send(controlAndStatusResponse);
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
            };

            _rmqConnectionProvider.NoRouteErrorEvent += (sender, ea) =>
            {
                lock (_lockingObject)
                {
                    if (_subscriptionsList.SessionIdUsed(ea.VconMessage.Header.SessionId) == true)
                    {
                        Log.Warning($"RMQ: Session \"{ea.VconMessage.Header.SessionId}\" ended with existing subscriptions. Removing subscriptions.");
                        _subscriptionsList.RemoveSubscriptionsBySessionId(ea.VconMessage.Header.SessionId);

                        if (_subscriptionsList.SessionIdUsed(ea.VconMessage.Header.SessionId) == false)
                        {
                            _timers[ea.VconMessage.Header.SessionId].Dispose();
                            _timers.Remove(ea.VconMessage.Header.SessionId);
                            _periodicDataList.Remove(ea.VconMessage.Header.SessionId);
                        }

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
                    if (_eventQueue.Count > 0 && _eventQueue.First().Key < DateTime.Now.ToFileTime())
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

                            //BitResponse bitResponse = new BitResponse(bitRequestVconEvent.BitRequest.Header.SessionId, new BitData(responseBitAccess, timestampEstimated));
                            //_rmqConnectionProvider.Send(bitResponse);

                            //if (responseObjectAccess is not null)
                            //{
                            //    ojbectSubscriptionVconEvent.MyCreator.MyManager.AddObjectDataPlusSubscriptionId(new ObjectDataPlusSubscriptionId(responseObjectAccess, timestampEstimated, ojbectSubscriptionVconEvent.MyCreator.SubscriptionId));
                            //}
                            bitSubscriptionVconEvent.MyCreator.UpdateNextBitSubscriptionVconEvent();
                            _eventQueue.Add(bitSubscriptionVconEvent.MyCreator.NextBitSubscriptionVconEvent.TimeKey, bitSubscriptionVconEvent.MyCreator.NextBitSubscriptionVconEvent);
                        }
                        else if (vconEvent is SendSubscriptionDataAsyncVconEvent sendSubscriptionDataAsyncVconEvent)
                        {
                            _rmqConnectionProvider.Send(sendSubscriptionDataAsyncVconEvent.SubscriptionManager.GetSubscriptionDataAsyncMessage());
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


            //while (true)
            //{
            //    lock (_lockingObject)
            //    {
            //        if (_udpTransferList.Count > 0)
            //        {
            //            Int64 key = _udpTransferList.First().Key;
            //            if (key < DateTime.Now.ToFileTime())
            //            {
            //                Subscription subscription = _udpTransferList[key];
            //                _udpTransferList.Remove(key);

            //                if(subscription.Removed == false)
            //                {
            //                    Int64 timestampBefore = DateTime.Now.ToFileTime();
            //                    ObjectAccess responseObjectAccess = _udpTransferHandler.PerformObjectAccess(subscription.DataAccess);
            //                    Int64 timestampAfter = DateTime.Now.ToFileTime();

            //                    if (responseObjectAccess is not null)
            //                    {

            //                        if (subscription.Id != 0)
            //                        {
            //                            // Is Subscription
            //                            _periodicDataList[subscription.SessionId].Add(new ObjectAcessAndSubscription(responseObjectAccess, subscription, (timestampBefore+timestampAfter)/2));
            //                            _udpTransferList.Add(DateTime.FromFileTimeUtc(key).AddMilliseconds(subscription.Period).ToFileTime(), subscription);
            //                        }
            //                        else
            //                        {
            //                            // Is ObjectRequest
            //                            _cq.Enqueue(new ObjectAcessAndSubscription(responseObjectAccess, subscription, (timestampBefore + timestampAfter) / 2));
            //                            _ = Task.Run(() => EmptyTheQueue());
            //                        }
            //                    }
            //                    else
            //                    {
            //                        // In case of timeout, responseObjectAccess will be null. In case of a subscription, add the next ObjectAccess neverthe less (with Time = now)
            //                        if (subscription.Id != 0)
            //                        {
            //                            // Is Subscription
            //                            _udpTransferList.Add(DateTime.Now.AddMilliseconds(subscription.Period).ToFileTime(), subscription);
            //                        }
            //                    }
            //                }





            //            }
            //        }

            //    }


            //    Thread.Sleep(1);
            //}
        }

        // Send ObjectResponse, called whenever there is one
        public void EmptyTheQueue()
        {
            while (_cq.IsEmpty == false)
            {
                if (_cq.TryDequeue(out ObjectAcessAndSubscription objdirResponseAndSubscription))
                {
                    //ObjectAccess vconObjDirFrame = new ObjectAccess(objdirResponseAndSubscription.ObjdirResponse.RequestResponseCode, objdirResponseAndSubscription.ObjdirResponse.Address, objdirResponseAndSubscription.ObjdirResponse.Index, objdirResponseAndSubscription.ObjdirResponse.Data);
                    ObjectData objectData = new ObjectData(objdirResponseAndSubscription.ObjectAccess, objdirResponseAndSubscription.Timestamp);

                    ObjectResponse objectResponse = new ObjectResponse(objdirResponseAndSubscription.Subscription.SessionId, objectData);
                    _rmqConnectionProvider.Send(objectResponse);
                }
            }
        }

        // Send SubscriptionDataAsync, called by Timer thread
        public void SendPeriodicData(object sessionId)
        {
            //string _sessionId = (string)sessionId;

            //lock (_lockingObject)
            //{
            //    List<ObjectDataPlusSubscriptionId> data = new List<ObjectDataPlusSubscriptionId>();

            //    foreach (var item in _periodicDataList[_sessionId])
            //    {
            //        data.Add(new ObjectDataPlusSubscriptionId(item.ObjectAccess, item.Timestamp, item.Subscription.Id));
            //    }

            //    _periodicDataList[_sessionId].Clear();

            //    SubscriptionDataAsync subscriptionDataAsync = new SubscriptionDataAsync(_sessionId, data, new List<BitDataPlusSubscriptionId>());
            //    _rmqConnectionProvider.Send(subscriptionDataAsync);
            //}
        }


        public void Dispose()
        {
            _rmqConnectionProvider?.Dispose();
            _udpTransferHandler?.Dispose();
        }


    }
}
