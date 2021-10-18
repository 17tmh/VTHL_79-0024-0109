using System;

namespace Vcon.Measurement
{
    public class MeasurementBitSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementBitSubscription MySubscription { get; }

        public MeasurementBitSubscriptionVconEvent(Int64 timeKey, MeasurementBitSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
