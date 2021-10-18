using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Measurement
{
    public class MeasurementSingleObjectAccess
    {
        public MeasurementManager MyManager { get; }
        public ObjectAccess ObjectAccess{ get; }
        public UInt32 Start { get; }
        public MeasurementSingleObjectAccessVconEvent SingleEvent { get; }

        public MeasurementSingleObjectAccess(MeasurementManager myManager, ObjectAccess objectAccess, UInt32 start)
        {
            MyManager = myManager;
            ObjectAccess = objectAccess;
            Start = start;
            SingleEvent = new MeasurementSingleObjectAccessVconEvent(DateTime.Now.AddMilliseconds(Start).ToFileTime(), this);
        }
    }
}
