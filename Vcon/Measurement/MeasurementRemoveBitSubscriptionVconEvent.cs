using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon.Measurement
{
    public class MeasurementRemoveBitSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementBitSubscription MySubscription { get; }

        public MeasurementRemoveBitSubscriptionVconEvent(Int64 timeKey, MeasurementBitSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
