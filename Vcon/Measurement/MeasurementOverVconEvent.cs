namespace Vcon.Measurement
{
    public class MeasurementOverVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementManager MyManager { get; }

        public MeasurementOverVconEvent(Int64 timeKey, MeasurementManager myManager)
        {
            TimeKey = timeKey;
            MyManager = myManager;
        }
    }
}
