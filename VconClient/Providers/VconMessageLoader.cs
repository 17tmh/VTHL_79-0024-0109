using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.Messages.Request;

namespace VconClient.Providers
{
    public class VconMessageLoader
    {
        public ControlAndStatusRequest GetControlAndStatusRequest()
        {
            string version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
            return new ControlAndStatusRequest(version, false, 500);
        }

        public ObjectRequest GetObjectRequest(string stringInput)
        {
            ObjDirRequest request = ObjDirRequest.TryBuildFromString(stringInput);

            if (request is not null)
            {
                return new ObjectRequest(request.ToObjectAccess());
            }
            else
            {
                return null;
            }
        }

        public ObjectSubscribeRequest GetObjectSubscribeRequest(string stringInput)
        {
            ObjDirRequest request = ObjDirRequest.TryBuildFromString(stringInput);

            if (request is not null)
            {
                return new ObjectSubscribeRequest(new ObjectSubcribeAccess(request.ToObjectAccess(), 500));
            }
            else
            {
                return null;
            }
        }

        public BitRequest GetBitRequest(string stringInput)
        {
            ObjDirRequest request = ObjDirRequest.TryBuildFromString(stringInput);

            if (request is not null)
            {
                List<Byte> toggle = new List<Byte>() { 0 };
                List<Byte> clear = new List<Byte>() { };
                List<Byte> set = new List<Byte>() { };
                List<Byte> read = new List<Byte>() { 0 };
                List<Byte> readResult = new List<Byte>() { };

                BitAccess bitAccess = new BitAccess("", request.Address, request.Index, toggle, clear, set, read, readResult);
                return new BitRequest(bitAccess);
            }
            else
            {
                return null;
            }
        }

        public BitSubscribeRequest GetBitSubscribeRequest(string stringInput)
        {
            ObjDirRequest request = ObjDirRequest.TryBuildFromString(stringInput);

            if (request is not null)
            {
                List<Byte> toggle = new List<Byte>() { 0 };
                List<Byte> clear = new List<Byte>() { };
                List<Byte> set = new List<Byte>() { };
                List<Byte> read = new List<Byte>() { 0 };
                List<Byte> readResult = new List<Byte>() { };

                BitAccess bitAccess = new BitAccess("", request.Address, request.Index, toggle, clear, set, read, readResult);
                return new BitSubscribeRequest(new BitSubscribeAccess(bitAccess, 500));
            }
            else
            {
                return null;
            }
        }

        public UnsubscribeRequest GetUnsubscribeRequest()
        {
            return new UnsubscribeRequest("DefaultSessionId_1");
        }

        public MeasurementRequest GetMeasurementRequest()
        {
            List<ObjectMeasurementAccess> objectMeasurementAccessList = new List<ObjectMeasurementAccess>();
            List<BitMeasurementAccess> bitMeasurementAccessList = new List<BitMeasurementAccess>();

            ObjectAccess objectAccess = new ObjectAccess(ObjectAccess.IdentifierRead, 0x2000, 0, 0);
            ObjectMeasurementAccess objectMeasurementAccess1 = new ObjectMeasurementAccess(objectAccess, 100, 2000, 50);

            objectMeasurementAccessList.Add(objectMeasurementAccess1);

            BitAccess bitAccess = new BitAccess("", 0x2000, 0,
                new List<Byte>() { 0 },
                new List<Byte>(),
                new List<Byte>(),
                new List<Byte>() { 0, 1, 2 },
                new List<Byte>()
                );
            BitMeasurementAccess bitMeasurementAccess = new BitMeasurementAccess(bitAccess, 1000, 1000, 100);

            bitMeasurementAccessList.Add(bitMeasurementAccess);

            return new MeasurementRequest("MyMeasurement", false, objectMeasurementAccessList, bitMeasurementAccessList);
        }
    }
}
