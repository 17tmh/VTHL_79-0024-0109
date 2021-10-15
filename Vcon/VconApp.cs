using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Reflection;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.VconEventArgs;
using Vcon.Udp;
using Vcon.Rmq;
using Vcon.Properties;


namespace Vcon
{
    public class VconApp : IVconApp
    {
        IUdpTransferHandler _udpTransferHandler;       // IDisposable 
        IVconRmqProvider _rmqConnectionProvider; // IDisposable 
        
        ISubscriptionsList _subscriptionsList;
        SortedList<Int64, Subscription> _udpTransferList;

        Object _lockingObject = new Object();

        ConcurrentQueue<ObjdirResponseAndSubscription> _cq;

        Dictionary<string, List<ObjdirResponseAndSubscription>> _periodicDataList;
        Dictionary<string, Timer> _timers;

        public VconApp(IVconRmqProvider rmqConnectionProvider, IUdpTransferHandler udpTransferHandler, ISubscriptionsList subscriptionsList)
        {
            //_jsonHandler = jsonHandler;
            _rmqConnectionProvider = rmqConnectionProvider;
            _udpTransferHandler = udpTransferHandler;
            _subscriptionsList = subscriptionsList;

            _udpTransferList = new SortedList<Int64, Subscription>();
            _cq = new ConcurrentQueue<ObjdirResponseAndSubscription>();

            _periodicDataList = new Dictionary<string, List<ObjdirResponseAndSubscription>>();
            _timers = new Dictionary<string, Timer>();
        }

        public void Init()
        {
            Log.Information(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product);
            Log.Information($"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}");
            Log.Information($"HL_EL: {Resources.HlelNumber}");
            Log.Information($"{Resources.Authors}");
            Log.Information(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company);
            Log.Information(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright);
            Log.Information("####################################");

            _udpTransferHandler.Init();

            try
            {
                Log.Information("RMQ: Connecting to RabbitQM / MessageBus.");
                _rmqConnectionProvider.Connect();
                Log.Information($"RMQ: Connection established. Declared queue \"{VconBase.VconQueueName}\" with bindings.");
            }
            catch (Exception ex)
            {
                throw new Exception("RMQ: Connection failed.", ex);
            }

            SubscribeToEvents();

            Log.Information($"VCON initialization done. VCON is ready.");
        }

        private void SubscribeToEvents()
        {
            _rmqConnectionProvider.VconMessageSent += (_, ea) => Log.Information($"RMQ: {ea.VconMessage.Header.Type} sent.");

            _rmqConnectionProvider.VconMessageReceived += (_, ea) =>
            {
                //Type messageType = ea.VconMessage.GetType();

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
                        _udpTransferList.Add(DateTime.Now.ToFileTime(), new Subscription(objectRequest.ObjectAccess, 0, objectRequest.Header.SessionId));
                    }
                }
                else if (ea.VconMessage is ObjectSubscribeRequest objectSubscribeRequest)
                {
                    Subscription subscription = new Subscription(objectSubscribeRequest.ObjectSubcribeAccess.ObjectAccess, objectSubscribeRequest.ObjectSubcribeAccess.Period, objectSubscribeRequest.Header.SessionId);
                    bool result;

                    lock (_lockingObject)
                    {
                        if (_periodicDataList.ContainsKey(subscription.SessionId) == false)
                        {
                            _periodicDataList.Add(subscription.SessionId, new List<ObjdirResponseAndSubscription>());
                            _timers.Add(subscription.SessionId, new Timer(callback: new TimerCallback(SendPeriodicData), subscription.SessionId, 1000, 1000));
                        }

                        result = _subscriptionsList.TryAddSubscription(subscription);

                        if (result)
                        {
                            _udpTransferList.Add(DateTime.Now.AddMilliseconds(subscription.Period).ToFileTime(), subscription);
                        }
                    }

                    SubscribeResponse subscribeResponse = new SubscribeResponse(objectSubscribeRequest.Header.SessionId, result, "", subscription.Id);
                    _rmqConnectionProvider.Send(subscribeResponse);
                }
                else if (ea.VconMessage is UnsubscribeRequest unsubscribeRequest)
                {
                    UnsubscribeResponse unsubscribeResponse;

                    lock (_lockingObject)
                    {
                        if (_subscriptionsList.IsValidPair(unsubscribeRequest.Header.SessionId, unsubscribeRequest.SubscriptionId))
                        {
                            _subscriptionsList.TryRemoveSubscriptionById(unsubscribeRequest.SubscriptionId);
                            unsubscribeResponse = new UnsubscribeResponse(unsubscribeRequest.Header.SessionId, true, "", unsubscribeRequest.SubscriptionId);

                            if (_subscriptionsList.SessionIdUsed(unsubscribeRequest.Header.SessionId) == false)
                            {
                                _timers[unsubscribeRequest.Header.SessionId].Dispose();
                                _timers.Remove(unsubscribeRequest.Header.SessionId);
                                _periodicDataList.Remove(unsubscribeRequest.Header.SessionId);
                            }

                        }
                        else
                        {
                            unsubscribeResponse = new UnsubscribeResponse(unsubscribeRequest.Header.SessionId, false, "Error", unsubscribeRequest.SubscriptionId);
                        }

                    }

                    _rmqConnectionProvider.Send(unsubscribeResponse);
                }
            };


            //_rmqConnectionProvider.ReceivedControl += (sender, ea) =>
            //{
            //    string jsonMessage = Encoding.UTF8.GetString(ea.Body.ToArray());

            //    if (_jsonHandler.TryParseJson<ControlAndStatusRequest>(jsonMessage, out ControlAndStatusRequest control) == ParsingResult.ValidVconMessage)
            //    {
            //        ControlAndStatusResponse status = new ControlAndStatusResponse(control.Header.SessionId, Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion, _subscriptionsList.GetSubscriptionIds());

            //        //VconStatus status = new VconStatus(control.Header.SessionId, $"{Resources.MajorVersion}.{Resources.MinorVersion}", _sessionHandler.GetSubscriptionIds());

            //        _rmqConnectionProvider.Send(status);
            //    }
            //};

            //_rmqConnectionProvider.ReceivedDirectRequest += (sender, ea) =>
            //{
            //    string jsonMessage = Encoding.UTF8.GetString(ea.Body.ToArray());

            //    if (_jsonHandler.TryParseJson<ObjectRequest>(jsonMessage, out ObjectRequest directRequest) == ParsingResult.ValidVconMessage)
            //    {
            //        lock (_lockingObject)
            //        {
            //            _udpTransferList.Add(DateTime.Now.ToFileTime(), new Subscription(directRequest.ObjectAccess, 0, directRequest.Header.SessionId));
            //        }
            //    }
            //};


            //_rmqConnectionProvider.ReceivedSubscribeRequest += (sender, ea) =>
            //{
            //    string jsonMessage = Encoding.UTF8.GetString(ea.Body.ToArray());

            //    if (_jsonHandler.TryParseJson<ObjectSubscribeRequest>(jsonMessage, out ObjectSubscribeRequest objectSubscribeRequest) == ParsingResult.ValidVconMessage)
            //    {
            //        Subscription subscription = new Subscription(objectSubscribeRequest.ObjectSubcribeAccess.ObjectAccess, objectSubscribeRequest.ObjectSubcribeAccess.Period, objectSubscribeRequest.Header.SessionId);
            //        bool result;

            //        lock (_lockingObject)
            //        {
            //            if (_periodicDataList.ContainsKey(subscription.SessionId) == false)
            //            {
            //                _periodicDataList.Add(subscription.SessionId, new List<ObjdirResponseAndSubscription>());
            //                _timers.Add(subscription.SessionId, new Timer(callback: new TimerCallback(SendPeriodicData), subscription.SessionId, 1000, 1000));
            //            }

            //            result = _subscriptionsList.TryAddSubscription(subscription);

            //            if (result)
            //            {
            //                _udpTransferList.Add(DateTime.Now.AddMilliseconds(subscription.Period).ToFileTime(), subscription);
            //            }
            //        }

            //        SubscribeResponse status = new SubscribeResponse(objectSubscribeRequest.Header.SessionId, result, "", subscription.Id);
            //        _rmqConnectionProvider.Send(status);
            //    }
            //};

            //_rmqConnectionProvider.ReceivedUnsubscribeRequest += (sender, ea) =>
            //{
            //    string jsonMessage = Encoding.UTF8.GetString(ea.Body.ToArray());

            //    if (_jsonHandler.TryParseJson<UnsubscribeRequest>(jsonMessage, out UnsubscribeRequest unsubscribeRequest) == ParsingResult.ValidVconMessage)
            //    {
            //        UnsubscribeResponse unsubscribeResponse;

            //        lock (_lockingObject)
            //        {
            //            if (_subscriptionsList.IsValidPair(unsubscribeRequest.Header.SessionId, unsubscribeRequest.SubscriptionId))
            //            {
            //                _subscriptionsList.TryRemoveSubscriptionById(unsubscribeRequest.SubscriptionId);
            //                unsubscribeResponse = new UnsubscribeResponse(unsubscribeRequest.Header.SessionId, true, "", unsubscribeRequest.SubscriptionId);

            //                if (_subscriptionsList.SessionIdUsed(unsubscribeRequest.Header.SessionId) == false)
            //                {
            //                    _timers[unsubscribeRequest.Header.SessionId].Dispose();
            //                    _timers.Remove(unsubscribeRequest.Header.SessionId);
            //                    _periodicDataList.Remove(unsubscribeRequest.Header.SessionId);
            //                }

            //            }
            //            else
            //            {
            //                unsubscribeResponse = new UnsubscribeResponse(unsubscribeRequest.Header.SessionId, false, "Error", unsubscribeRequest.SubscriptionId);
            //            }

            //        }

            //        _rmqConnectionProvider.Send(unsubscribeResponse);
            //    }
            //};

            _rmqConnectionProvider.NoRouteErrorEvent += (sender, ea) =>
            {
                lock (_lockingObject)
                {
                    if (_subscriptionsList.SessionIdUsed(ea.VconMessage.Header.SessionId) == true)
                    {
                        Log.Warning($"Session \"{ea.VconMessage.Header.SessionId}\" ended with existing subscriptions. Removing subscriptions.");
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

            //_rmqConnectionProvider.BasicReturnEvent += (_, ea) =>
            //{
            //    string jsonMessage = Encoding.UTF8.GetString(ea.Body.ToArray());
            //    if (_jsonHandler.TryParseJson(jsonMessage, out IVconMessage output) == ParsingResult.ValidVconMessage)
            //    {
            //        lock (_lockingObject)
            //        {
            //            if (_subscriptionsList.SessionIdUsed(output.Header.SessionId) == true)
            //            {
            //                Log.Warning($"Session {output.Header.SessionId} ended with existing subscriptions. Removing subscriptions.");
            //                _subscriptionsList.RemoveSubscriptionsBySessionId(output.Header.SessionId);

            //                if (_subscriptionsList.SessionIdUsed(output.Header.SessionId) == false)
            //                {
            //                    _timers[output.Header.SessionId].Dispose();
            //                    _timers.Remove(output.Header.SessionId);
            //                    _periodicDataList.Remove(output.Header.SessionId);
            //                }

            //            }
            //            else
            //            {
            //                Log.Warning($"No route!");
            //            }
            //        }
            //    }
            //    else
            //    {
            //        throw new Exception("NO ROUTE but was no VconMessage!");
            //    }
            //};
        }

        public void Run()
        {
            while (true)
            {
                lock (_lockingObject)
                {
                    if (_udpTransferList.Count > 0)
                    {
                        Int64 key = _udpTransferList.First().Key;
                        if (key < DateTime.Now.ToFileTime())
                        {
                            Subscription subscription = _udpTransferList[key];
                            _udpTransferList.Remove(key);

                            if(subscription.Removed == false)
                            {
                                Int64 timestampBefore = DateTime.Now.ToFileTime();
                                //ObjDirRequest request = new ObjDirRequest((ObjDirRequest.RequestCode)subscription.DataAccess.AccessCode, subscription.DataAccess.Address, subscription.DataAccess.Index, subscription.DataAccess.Data);
                                ObjDirResponse response = _udpTransferHandler.SendAndReceive((ObjDirRequest)subscription.DataAccess.ToObjDirFrame());
                                Int64 timestampAfter = DateTime.Now.ToFileTime();

                                if (response is not null)
                                {
                                    if (subscription.Id != 0)
                                    {
                                        // Subscription
                                        _periodicDataList[subscription.SessionId].Add(new ObjdirResponseAndSubscription(response, subscription, (timestampBefore+timestampAfter)/2));
                                        _udpTransferList.Add(DateTime.FromFileTimeUtc(key).AddMilliseconds(subscription.Period).ToFileTime(), subscription);
                                    }
                                    else
                                    {
                                        // Direct Request
                                        _cq.Enqueue(new ObjdirResponseAndSubscription(response, subscription, (timestampBefore + timestampAfter) / 2));
                                        _ = Task.Run(() => EmptyTheQueue());
                                    }
                                }
                                else
                                {
                                    if (subscription.Id != 0)
                                    {
                                        // Subscription
                                        _udpTransferList.Add(DateTime.Now.AddMilliseconds(subscription.Period).ToFileTime(), subscription);
                                    }
                                }
                            }





                        }
                    }

                }


                Thread.Sleep(1);
            }
        }

        // Send VconDirectResponse
        // Called whenever there is one
        public void EmptyTheQueue()
        {
            while (_cq.IsEmpty == false)
            {
                if (_cq.TryDequeue(out ObjdirResponseAndSubscription objdirResponseAndSubscription))
                {
                    //ObjectAccess vconObjDirFrame = new ObjectAccess(objdirResponseAndSubscription.ObjdirResponse.RequestResponseCode, objdirResponseAndSubscription.ObjdirResponse.Address, objdirResponseAndSubscription.ObjdirResponse.Index, objdirResponseAndSubscription.ObjdirResponse.Data);
                    ObjectData objectData = new ObjectData(objdirResponseAndSubscription.ObjdirResponse.ToObjectAccess(), objdirResponseAndSubscription.Timestamp);
                    ObjectResponse objectResponse = new ObjectResponse(objdirResponseAndSubscription.Subscription.SessionId, objectData);
                    _rmqConnectionProvider.Send(objectResponse);
                }
            }
        }

        // Send PeriodicData
        // Called by Timer thread
        public void SendPeriodicData(object sessionId)
        {
            string _sessionId = (string)sessionId;

            lock (_lockingObject)
            {
                List<ObjectDataPlusSubscriptionId> data = new List<ObjectDataPlusSubscriptionId>();

                foreach (var item in _periodicDataList[_sessionId])
                {
                    //ObjectAccess vconObjDirFrame = new ObjectAccess(item.ObjdirResponse.RequestResponseCode, item.ObjdirResponse.Address, item.ObjdirResponse.Index, item.ObjdirResponse.Data);
                    data.Add(new ObjectDataPlusSubscriptionId(item.ObjdirResponse.ToObjectAccess(), item.Timestamp, item.Subscription.Id));
                }

                _periodicDataList[_sessionId].Clear();

                SubscriptionDataAsync subscriptionDataAsync = new SubscriptionDataAsync(_sessionId, data, new List<BitDataPlusSubscriptionId>());
                _rmqConnectionProvider.Send(subscriptionDataAsync);
            }
        }


        public void Dispose()
        {
            _rmqConnectionProvider?.Dispose();
            _udpTransferHandler?.Dispose();
        }


    }
}
