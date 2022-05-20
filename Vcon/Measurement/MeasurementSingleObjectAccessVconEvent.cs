namespace Vcon.Measurement
{
    public class MeasurementSingleObjectAccessVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementSingleObjectAccess MySingleObjectAccess { get; }

        public MeasurementSingleObjectAccessVconEvent(Int64 timeKey, MeasurementSingleObjectAccess mySingleObjectAccess)
        {
            TimeKey = timeKey;
            MySingleObjectAccess = mySingleObjectAccess;
        }
    }
}
