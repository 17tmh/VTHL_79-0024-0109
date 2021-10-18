using System;
using System.Collections.Generic;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.Messages.Request;

namespace Vcon.Measurement
{
    public class MeasurementManager
    {
        public string MeasurementId { get; }
        public bool PublicResponse { get; }

        public UInt32 StartPlusDurationMaximum { get; private set; }
        public bool MeasurementFinished { get; private set; }

        private UInt64 _counter; // Should be enough to never have problems.
        //private Dictionary<string, ObjectSubscription> _objectSubscriptions;
        //private Dictionary<string, BitSubscription> _bitSubscriptions;

        private List<ObjectData> _objectDataList;
        private List<BitData> _bitDataList;

        public MeasurementManager(MeasurementRequest measurementRequest)
        {
            MeasurementId = measurementRequest.MeasurementId;
            PublicResponse = measurementRequest.PublicResponse;

            _objectDataList = new List<ObjectData>();
            _bitDataList = new List<BitData>();

            foreach (var item in measurementRequest.ObjectMeasurementAccessList)
            {
                if(item.Period == 0 || item.Duration == 0)
                {

                }
                else
                {

                    //_objectSubscriptions.Add
                }
            }


        }

        private void UpdateStartPlusDurationMaximum(UInt32 startPlusDuration)
        {
            if(startPlusDuration > StartPlusDurationMaximum)
            {
                StartPlusDurationMaximum = startPlusDuration;
            }
        }
    }
}
