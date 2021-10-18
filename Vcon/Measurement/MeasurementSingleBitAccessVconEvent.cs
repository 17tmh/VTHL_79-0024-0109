using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon.Measurement
{
    public class MeasurementSingleBitAccessVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementSingleBitAccess MySingleBitAccess { get; }

        public MeasurementSingleBitAccessVconEvent(Int64 timeKey, MeasurementSingleBitAccess mySingleBitAccess)
        {
            TimeKey = timeKey;
            MySingleBitAccess = mySingleBitAccess;
        }
    }
}
