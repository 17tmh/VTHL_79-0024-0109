using System;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Measurement
{
    public class MeasurementBitSubscription
    {
        public MeasurementManager MyManager { get; }
        public BitAccess BitAccess { get; }
        public UInt32 Start { get; }
        public UInt32 Duration { get; }
        public UInt32 Period { get; }

        public MeasurementBitSubscriptionVconEvent NextEvent { get; private set; }
        public MeasurementRemoveBitSubscriptionVconEvent RemoveEvent { get; }

        public MeasurementBitSubscription(MeasurementManager myManager, BitAccess bitAccess, UInt32 start, UInt32 duration, UInt32 period)
        {
            MyManager = myManager;
            BitAccess = bitAccess;
            Start = start;
            Duration = duration;
            Period = period;

            NextEvent = new MeasurementBitSubscriptionVconEvent(DateTime.Now.AddMilliseconds(Start).ToFileTime(), this);
            RemoveEvent = new MeasurementRemoveBitSubscriptionVconEvent(DateTime.Now.AddMilliseconds(Start + Duration).ToFileTime(), this);
        }

        public void UpdateNextEvent()
        {
            NextEvent = new MeasurementBitSubscriptionVconEvent(DateTime.FromFileTime(NextEvent.TimeKey).AddMilliseconds(Period).ToFileTime(), this);
        }
    }
}
