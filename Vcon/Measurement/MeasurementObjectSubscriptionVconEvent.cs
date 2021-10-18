using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon.Measurement
{
    public class MeasurementObjectSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementObjectSubscription MySubscription { get; }

        public MeasurementObjectSubscriptionVconEvent(Int64 timeKey, MeasurementObjectSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
