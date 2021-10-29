using System;
using System.Collections.Generic;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.Messages.Request;

namespace Vcon.Measurement
{
    public class MeasurementManager
    {
        public string SessionId { get; }
        public string MeasurementId { get; }
        public bool PublicResponse { get; }

        public bool MeasurementFinished { get; private set; }

        public MeasurementOverVconEvent OverEvent { get; }

        private UInt32 _startPlusDurationMaximum;

        private List<MeasurementObjectSubscription> _objectSubscriptions;
        private List<MeasurementBitSubscription> _bitSubscriptions;

        private List<MeasurementSingleObjectAccess> _objectAccesses;
        private List<MeasurementSingleBitAccess> _bitAccesses;

        public List<IVconEvent> AllEvents { get {
                List<IVconEvent> tempList = new List<IVconEvent>();
                foreach (var item in _objectAccesses)
                {
                    tempList.Add(item.SingleEvent);
                }
                foreach (var item in _bitAccesses)
                {
                    tempList.Add(item.SingleEvent);
                }
                foreach (var item in _objectSubscriptions)
                {
                    tempList.Add(item.NextEvent);
                    tempList.Add(item.RemoveEvent);
                }
                foreach (var item in _bitSubscriptions)
                {
                    tempList.Add(item.NextEvent);
                    tempList.Add(item.RemoveEvent);
                }
                return tempList;
            } }

        private List<ObjectData> _objectDataList;
        private List<BitData> _bitDataList;
        
        
        public MeasurementManager(MeasurementRequest measurementRequest)
        {
            SessionId = measurementRequest.Header.SessionId;
            MeasurementId = measurementRequest.MeasurementId;
            PublicResponse = measurementRequest.PublicResponse;

            _objectSubscriptions = new List<MeasurementObjectSubscription>();
            _bitSubscriptions = new List<MeasurementBitSubscription>();

            _objectAccesses = new List<MeasurementSingleObjectAccess>();
            _bitAccesses = new List<MeasurementSingleBitAccess>();

            _objectDataList = new List<ObjectData>();
            _bitDataList = new List<BitData>();

            foreach (var item in measurementRequest.ObjectMeasurementAccessList)
            {
                UpdateStartPlusDurationMaximum(item.StartInMs + item.DurationInMs);
                if (item.PeriodInMs == 0 || item.DurationInMs == 0)
                {
                    _objectAccesses.Add(new MeasurementSingleObjectAccess(this, item.ObjectAccess, item.StartInMs));
                }
                else
                {
                    _objectSubscriptions.Add(new MeasurementObjectSubscription(this, item.ObjectAccess, item.StartInMs, item.DurationInMs, item.PeriodInMs));
                }
            }

            foreach (var item in measurementRequest.BitMeasurementAccessList)
            {
                UpdateStartPlusDurationMaximum(item.StartInMs + item.DurationInMs);
                if (item.PeriodInMs == 0 || item.DurationInMs == 0)
                {
                    _bitAccesses.Add(new MeasurementSingleBitAccess(this, item.BitAccess, item.StartInMs));
                }
                else
                {
                    _bitSubscriptions.Add(new MeasurementBitSubscription(this, item.BitAccess, item.StartInMs, item.DurationInMs, item.PeriodInMs));
                }
            }

            OverEvent = new MeasurementOverVconEvent(DateTime.Now.AddMilliseconds(_startPlusDurationMaximum).ToFileTime(), this);
        }

        private void UpdateStartPlusDurationMaximum(UInt32 startPlusDuration)
        {
            if(startPlusDuration > _startPlusDurationMaximum)
            {
                _startPlusDurationMaximum = startPlusDuration;
            }
        }

        public void AddObjectData(ObjectData objectData)
        {
            _objectDataList.Add(objectData);
        }

        public void AddBitData(BitData bitData)
        {
            _bitDataList.Add(bitData);
        }

        public MeasurementDataAsync GetMeasurementDataAsyncMessage(Int64 timestamp)
        {
            return new MeasurementDataAsync(Header.DirectionFromVconToClient, SessionId, MeasurementId, timestamp, _objectDataList, _bitDataList);
        }

        public MeasurementDataAsync GetPublicMeasurementDataAsyncMessage(Int64 timestamp)
        {
            return new MeasurementDataAsync(Header.DirectionFromVconToListener, SessionId, MeasurementId, timestamp, _objectDataList, _bitDataList);
        }
    }
}
