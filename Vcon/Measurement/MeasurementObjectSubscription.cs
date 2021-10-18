using System;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Measurement
{
    public class MeasurementObjectSubscription
    {
        public MeasurementManager MyManager { get; }
        public ObjectAccess ObjectAccess { get; }
        public UInt32 Start { get; }
        public UInt32 Duration { get; }
        public UInt32 Period { get; }

        public MeasurementObjectSubscriptionVconEvent NextEvent { get; private set; }
        public MeasurementRemoveObjectSubscriptionVconEvent RemoveEvent { get; }

        public MeasurementObjectSubscription(MeasurementManager myManager, ObjectAccess objectAccess, UInt32 start, UInt32 duration, UInt32 period)
        {
            MyManager = myManager;
            ObjectAccess = objectAccess;
            Start = start;
            Duration = duration;
            Period = period;

            NextEvent = new MeasurementObjectSubscriptionVconEvent(DateTime.Now.AddMilliseconds(Start).ToFileTime(), this);
            RemoveEvent = new MeasurementRemoveObjectSubscriptionVconEvent(DateTime.Now.AddMilliseconds(Start + Duration).ToFileTime(), this);
        }

        public void UpdateNextEvent()
        {
            NextEvent = new MeasurementObjectSubscriptionVconEvent(DateTime.FromFileTime(NextEvent.TimeKey).AddMilliseconds(Period).ToFileTime(), this);
        }
    }
}
