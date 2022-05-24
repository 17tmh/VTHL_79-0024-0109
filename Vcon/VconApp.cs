using ProfiConfig.Utils;
using RabbitMQ.Client.Exceptions;
using Serilog;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using TmfLogging;
using Vcon.Measurement;
using Vcon.ObjectRequestBitRequest;
using Vcon.Properties;
using Vcon.Rmq;
using Vcon.Subscriptions;
using Vcon.Udp;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;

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

        private UInt32 _delayInMs;

        private string _logDir;

        public VconApp(IVconRmqProvider rmqConnectionProvider, IUdpTransferHandler udpTransferHandler)
        {
            _rmqConnectionProvider = rmqConnectionProvider;
            _udpTransferHandler = udpTransferHandler;

            _eventQueue = new SortedList<Int64, IVconEvent>();
            _subscriptionHandler = new Dictionary<string, SubscriptionManager>();
            _measurementHandler = new Dictionary<string, MeasurementManager>();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                _logDir = @"c:\Users\haschkt\VconMeasurements\";
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                _logDir = @"/VconMeasurements/";
            }
            else
            {
                Debug.Assert(false);
            }
        }

        private List<string> GetAllSubscriptionIds()
        {
            List<string> tempList = new List<string>();
            foreach (var item1 in _subscriptionHandler)
            {
                foreach (var item2 in item1.Value.GetAllSubscriptionsIds())
                {
                    tempList.Add(item2);
                }
            }
            return tempList;
        }

        private List<string> GetAllMeasurementIds()
        {
            List<string> tempList = new List<string>();
            foreach (var item in _measurementHandler)
            {
                tempList.Add(item.Value.MeasurementId);
            }
            return tempList;
        }

        private List<string> GetYourMeasurementIds(string sessionId)
        {
            List<string> tempList = new List<string>();
            foreach (var item in _measurementHandler)
            {
                if (item.Value.SessionId == sessionId)
                {
                    tempList.Add(item.Value.MeasurementId);
                }
            }
            return tempList;
        }

        private List<string> GetPublicMeasurementIds()
        {
            List<string> tempList = new List<string>();
            foreach (var item in _measurementHandler)
            {
                if (item.Value.PublicResponse == true)
                {
                    tempList.Add(item.Value.MeasurementId);
                }
            }
            return tempList;
        }

        public void Init()
        {
            TcTmfConstants.WriteTmfComponentName("VCON");
            TcTmfConstants.WriteTmfLoggingFolder(_logDir);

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
            string ProductName = "???";
            string HlelNumber = "???";
            string SupportInfo = "???";

            Misc.GetAssemblyMetadata(typeof(VconApp), out string ExeName,
                                                      out string ExeInformationalVersion,
                                                      out string ExeAuthors,
                                                      out string ExeCopyright);

            Misc.GetAssemblyMetadata(typeof(ObjDirFrame), out string Hs4LibName,
                                                          out string Hs4LibInformationalVersion,
                                                          out string Hs4LibAuthors,
                                                          out string Hs4LibCopyright);

            Misc.GetAssemblyMetadata(typeof(IVconMessage), out string VconLibName,
                                                           out string VconLibInformationalVersion,
                                                           out string VconLibAuthors,
                                                           out string VconLibCopyright);

            Log.Information($"Product Name: {ProductName}");
            Log.Information($"Product HL-EL-Number: {HlelNumber}");
            Log.Information($"Contact {SupportInfo} for support.");
            Log.Information($"");
            Log.Information($"Application:");
            Log.Information($"===============");
            Log.Information($"{ExeName}");
            Log.Information($"Version: {ExeInformationalVersion}");
            Log.Information($"{ExeAuthors}");
            Log.Information($"{ExeCopyright}");
            Log.Information($"");
            Log.Information($"Class libraries:");
            Log.Information($"===============");
            Log.Information($"{Hs4LibName}");
            Log.Information($"Version: {Hs4LibInformationalVersion}");
            Log.Information($"{Hs4LibAuthors}");
            Log.Information($"{Hs4LibCopyright}");
            Log.Information($"");
            Log.Information($"{VconLibName}");
            Log.Information($"Version: {VconLibInformationalVersion}");
            Log.Information($"{VconLibAuthors}");
            Log.Information($"{VconLibCopyright}");
            Log.Information($"");
            Log.Information($"####################################");
            Log.Information($"");
        }

        private void SubscribeToEvents()
        {
            _rmqConnectionProvider.VconMessageSent += (_, ea) => Log.Information($"RMQ: {ea.VconMessage.Header.Type} sent.");

            _rmqConnectionProvider.VconMessageReceived += (_, ea) =>
            {
                Log.Information($"RMQ: {ea.VconMessage.Header.Type} received.");

                if (ea.VconMessage is ControlAndStatusRequest controlAndStatusRequest)
                {
                    lock (_lockingObject)
                    {
                        string version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
                        UInt32 subscriptionDataAsyncPeriode = SubscriptionManager.DefaultSubscriptionDataAsyncPeriod;
                        List<string> yourSubscriptionIds = new List<string>();

                        if (_subscriptionHandler.TryGetValue(controlAndStatusRequest.Header.SessionId, out SubscriptionManager subscriptionManager) == true)
                        {
                            if (controlAndStatusRequest.SetSubscriptionDataAsyncPeriode)
                            {
                                subscriptionManager.SubscriptionDataAsyncPeriod = controlAndStatusRequest.NewSubscriptionDataAsyncPeriode;
                            }

                            subscriptionDataAsyncPeriode = subscriptionManager.SubscriptionDataAsyncPeriod;
                            yourSubscriptionIds = subscriptionManager.GetAllSubscriptionsIds();
                        }

                        _rmqConnectionProvider.Send(new ControlAndStatusResponse(controlAndStatusRequest.Header.SessionId, version, subscriptionDataAsyncPeriode, GetAllSubscriptionIds(), yourSubscriptionIds, GetAllMeasurementIds(), GetYourMeasurementIds(controlAndStatusRequest.Header.SessionId), GetPublicMeasurementIds(), _delayInMs));
                    }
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
                    lock (_lockingObject)
                    {
                        if (_measurementHandler.TryGetValue(measurementRequest.MeasurementId, out MeasurementManager measurementManager) == false)
                        {
                            measurementManager = new MeasurementManager(measurementRequest);
                            _measurementHandler.Add(measurementManager.MeasurementId, measurementManager);

                            if (measurementManager.AllEvents.Count == 0)
                            {
                                _rmqConnectionProvider.Send(new MeasurementResponse(measurementRequest.Header.SessionId, false, "MeasurementRequest is empty.", ""));
                                _measurementHandler.Remove(measurementManager.MeasurementId);
                            }
                            else
                            {
                                foreach (var item in measurementManager.AllEvents)
                                {
                                    _eventQueue.Add(item.TimeKey, item);
                                }
                                _eventQueue.Add(measurementManager.OverEvent.TimeKey, measurementManager.OverEvent);
                                _rmqConnectionProvider.Send(new MeasurementResponse(measurementRequest.Header.SessionId, true, "", measurementRequest.MeasurementId));
                            }
                        }
                        else
                        {
                            _rmqConnectionProvider.Send(new MeasurementResponse(measurementRequest.Header.SessionId, false, "MeasurementId already running.", ""));
                        }
                    }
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
                // Work with Monitor because a simple lock(){} ist not enough here
                // Check out the lines at the end of the while loop
                try
                {
                    Monitor.Enter(_lockingObject);

                    while (_eventQueue.Count > 0 && _eventQueue.First().Key < DateTime.Now.ToFileTime())
                    {
                        // First examination: _delayInMs < 30ms seems to be okay
                        // Above that there is a situation where VCON can no longer serve all requests.
                        // _delayInMs then increases continuously.
                        TimeSpan delayAsTimeSpan = DateTime.Now - DateTime.FromFileTime(_eventQueue.First().Key);
                        _delayInMs = (UInt32)delayAsTimeSpan.TotalMilliseconds;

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
                            ObjectAccess responseObjectAccess = _udpTransferHandler.PerformObjectAccess(ojbectSubscriptionVconEvent.MySubscription.ObjectAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            if (responseObjectAccess is not null)
                            {
                                ojbectSubscriptionVconEvent.MySubscription.MyManager.AddObjectDataPlusSubscriptionId(new ObjectDataPlusSubscriptionId(responseObjectAccess, timestampEstimated, ojbectSubscriptionVconEvent.MySubscription.SubscriptionId));
                            }
                            ojbectSubscriptionVconEvent.MySubscription.UpdateNextObjectSubscriptionVconEvent();
                            _eventQueue.Add(ojbectSubscriptionVconEvent.MySubscription.NextObjectSubscriptionVconEvent.TimeKey, ojbectSubscriptionVconEvent.MySubscription.NextObjectSubscriptionVconEvent);
                        }
                        else if (vconEvent is BitSubscriptionVconEvent bitSubscriptionVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            BitAccess responseBitAcess = _udpTransferHandler.PerformBitAccess(bitSubscriptionVconEvent.MySubscription.BitAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            bitSubscriptionVconEvent.MySubscription.MyManager.AddBitDataPlusSubscriptionId(new BitDataPlusSubscriptionId(responseBitAcess, timestampEstimated, bitSubscriptionVconEvent.MySubscription.SubscriptionId));
                            bitSubscriptionVconEvent.MySubscription.UpdateNextBitSubscriptionVconEvent();
                            _eventQueue.Add(bitSubscriptionVconEvent.MySubscription.NextBitSubscriptionVconEvent.TimeKey, bitSubscriptionVconEvent.MySubscription.NextBitSubscriptionVconEvent);
                        }
                        else if (vconEvent is SendSubscriptionDataAsyncVconEvent sendSubscriptionDataAsyncVconEvent)
                        {
                            // Send cloned object in task!
                            SubscriptionDataAsync clonedSubscriptionDataAsync = (SubscriptionDataAsync)sendSubscriptionDataAsyncVconEvent.MyManager.GetSubscriptionDataAsyncMessage().Clone();
                            Task.Run(() =>
                            {
                                lock (_lockingObject)
                                {
                                    _rmqConnectionProvider.Send(clonedSubscriptionDataAsync);
                                }
                            });

                            sendSubscriptionDataAsyncVconEvent.MyManager.ClearSubscriptionDataLists();

                            if (sendSubscriptionDataAsyncVconEvent.MyManager.LastRoundSignal == false)
                            {
                                sendSubscriptionDataAsyncVconEvent.MyManager.UpdateNextSendSubscriptionDataAsyncVconEvent();
                                _eventQueue.Add(sendSubscriptionDataAsyncVconEvent.MyManager.NextSendSubscriptionDataAsyncVconEvent.TimeKey, sendSubscriptionDataAsyncVconEvent.MyManager.NextSendSubscriptionDataAsyncVconEvent);
                            }
                        }
                        else if (vconEvent is MeasurementSingleObjectAccessVconEvent measurementSingleObjectAccessVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            ObjectAccess responseObjectAccess = _udpTransferHandler.PerformObjectAccess(measurementSingleObjectAccessVconEvent.MySingleObjectAccess.ObjectAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            if (responseObjectAccess is not null)
                            {
                                measurementSingleObjectAccessVconEvent.MySingleObjectAccess.MyManager.AddObjectData(new ObjectData(responseObjectAccess, timestampEstimated));
                            }
                        }
                        else if (vconEvent is MeasurementSingleBitAccessVconEvent measurementSingleBitAccessVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            BitAccess responseBitAccess = _udpTransferHandler.PerformBitAccess(measurementSingleBitAccessVconEvent.MySingleBitAccess.BitAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;

                            measurementSingleBitAccessVconEvent.MySingleBitAccess.MyManager.AddBitData(new BitData(responseBitAccess, timestampEstimated));
                        }
                        else if (vconEvent is MeasurementObjectSubscriptionVconEvent measurementObjectSubscriptionVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            ObjectAccess responseObjectAccess = _udpTransferHandler.PerformObjectAccess(measurementObjectSubscriptionVconEvent.MySubscription.ObjectAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;
                            if (responseObjectAccess is not null)
                            {
                                measurementObjectSubscriptionVconEvent.MySubscription.MyManager.AddObjectData(new ObjectData(responseObjectAccess, timestampEstimated));
                            }
                            measurementObjectSubscriptionVconEvent.MySubscription.UpdateNextEvent();
                            _eventQueue.Add(measurementObjectSubscriptionVconEvent.MySubscription.NextEvent.TimeKey, measurementObjectSubscriptionVconEvent.MySubscription.NextEvent);
                        }
                        else if (vconEvent is MeasurementBitSubscriptionVconEvent measurementBitSubscriptionVconEvent)
                        {
                            Int64 timestampBefore = DateTime.Now.ToFileTime();
                            BitAccess responseBitAccess = _udpTransferHandler.PerformBitAccess(measurementBitSubscriptionVconEvent.MySubscription.BitAccess);
                            Int64 timestampAfter = DateTime.Now.ToFileTime();
                            Int64 timestampEstimated = (timestampBefore + timestampAfter) / 2;

                            measurementBitSubscriptionVconEvent.MySubscription.MyManager.AddBitData(new BitData(responseBitAccess, timestampEstimated));

                            measurementBitSubscriptionVconEvent.MySubscription.UpdateNextEvent();
                            _eventQueue.Add(measurementBitSubscriptionVconEvent.MySubscription.NextEvent.TimeKey, measurementBitSubscriptionVconEvent.MySubscription.NextEvent);
                        }
                        else if (vconEvent is MeasurementRemoveObjectSubscriptionVconEvent measurementRemoveObjectSubscriptionVconEvent)
                        {
                            _eventQueue.Remove(measurementRemoveObjectSubscriptionVconEvent.MySubscription.NextEvent.TimeKey);
                        }
                        else if (vconEvent is MeasurementRemoveBitSubscriptionVconEvent measurementRemoveBitSubscriptionVconEvent)
                        {
                            _eventQueue.Remove(measurementRemoveBitSubscriptionVconEvent.MySubscription.NextEvent.TimeKey);
                        }
                        else if (vconEvent is MeasurementOverVconEvent measurementOverVconEvent)
                        {
                            Int64 endOfMeasurementTime = DateTime.Now.ToFileTime();

                            MeasurementDataAsync measurementDataAsync = measurementOverVconEvent.MyManager.GetMeasurementDataAsyncMessage(endOfMeasurementTime);
                            MeasurementDataAsync clonedMeasurementDataAsync = (MeasurementDataAsync)measurementDataAsync.Clone();
                            Task.Run(() =>
                            {
                                lock (_lockingObject)
                                {
                                    _rmqConnectionProvider.Send(clonedMeasurementDataAsync);
                                }
                            });

                            if (measurementOverVconEvent.MyManager.PublicResponse == true)
                            {
                                MeasurementDataAsync clonedMeasurementDataAsyncpublic = (MeasurementDataAsync)measurementOverVconEvent.MyManager.GetPublicMeasurementDataAsyncMessage(endOfMeasurementTime).Clone();
                                Task.Run(() =>
                                {
                                    lock (_lockingObject)
                                    {
                                        _rmqConnectionProvider.Send(clonedMeasurementDataAsyncpublic, false);
                                    }
                                });
                            }
                            //MeasurementDataAsync clonedMeasurementDataAsync2 = (MeasurementDataAsync)clonedMeasurementDataAsync.Clone();
                            string fileName = _logDir + $"{measurementOverVconEvent.MyManager.MeasurementId}_{DateTime.Now.ToFileTime()}.txt";
                            File.WriteAllText(fileName, DateTime.Now.ToString());

                            VconTmfLogger.WriteTmfFile(measurementDataAsync);

                            _measurementHandler.Remove(measurementOverVconEvent.MyManager.MeasurementId);
                        }

                        // Give other threads the opportunity to get the _lockingObject in case that the events are too dense to get out of the while-loop.
                        Monitor.Exit(_lockingObject);
                        Monitor.Enter(_lockingObject);
                    }
                }
                finally
                {
                    Monitor.Exit(_lockingObject);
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
