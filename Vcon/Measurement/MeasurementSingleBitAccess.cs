using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Measurement
{
    public class MeasurementSingleBitAccess
    {
        public MeasurementManager MyManager { get; }
        public BitAccess BitAccess { get; }
        public UInt32 Start { get; }
        public MeasurementSingleBitAccessVconEvent SingleEvent { get; }

        public MeasurementSingleBitAccess(MeasurementManager myManager, BitAccess bitAccess, UInt32 start)
        {
            MyManager = myManager;
            BitAccess = bitAccess;
            Start = start;
            SingleEvent = new MeasurementSingleBitAccessVconEvent(DateTime.Now.AddMilliseconds(Start).ToFileTime(), this);
        }


    }
}
