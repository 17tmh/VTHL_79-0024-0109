using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.NUnitTests
{
    public class JsonHandlerTest
    {
        JsonHandler _jsonHandler;

        List<IVconMessage> _exampleList = new List<IVconMessage>();

        VconControl _vconControl;
        VconStatus _vconStatus;
        VconDirectRequest _vconDirectRequest;
        VconDirectResponse _vconDirectResponse;
        VconSubscribeRequest _vconSubscribeRequest;
        VconSubscribeResponse _vconSubscribeResponse;
        VconPeriodicData _vconPeriodicData;
        VconUnsubscribeRequest _vconUnsubscribeRequest;
        VconUnsubscribeResponse _vconUnsubscribeResponse;

        [SetUp]
        public void Setup()
        {
            _jsonHandler = new JsonHandler();

            _exampleList = new List<IVconMessage>();

            string sesssionId = "TestSession";
            string version = "TestVersion";

            _vconControl = new VconControl();
            _vconStatus = new VconStatus(sesssionId, version, new List<UInt32>());
            _vconDirectRequest = new VconDirectRequest(1, 2, 3, 4);
            _vconDirectResponse = new VconDirectResponse(sesssionId, new VconObjDirFrame(5, 6, 7, 8), 1234567890);
            _vconSubscribeRequest = new VconSubscribeRequest(1, 2, 3, 4, 100);
            _vconSubscribeResponse = new VconSubscribeResponse(sesssionId, true, "none", 1);
            _vconPeriodicData = new VconPeriodicData(sesssionId, new List<VconFrameAndTimeAndId>());
            _vconUnsubscribeRequest = new VconUnsubscribeRequest();
            _vconUnsubscribeResponse = new VconUnsubscribeResponse(sesssionId, true, "none", 1);

            _exampleList.Add(_vconControl);
            _exampleList.Add(_vconStatus);
            _exampleList.Add(_vconDirectRequest);
            _exampleList.Add(_vconDirectResponse);
            _exampleList.Add(_vconSubscribeRequest);
            _exampleList.Add(_vconSubscribeResponse);
            _exampleList.Add(_vconPeriodicData);
            _exampleList.Add(_vconUnsubscribeRequest);
            _exampleList.Add(_vconUnsubscribeResponse);
        }

        [Test]
        public void GetSchemaFiles()
        {
            foreach (var type in _jsonHandler.GetTypesArray())
            {
                string jsonSchema = _jsonHandler.GetJsonSchema(type);
                string fileName;
                fileName = $"{type.Name}_schema.json";
                File.WriteAllText(fileName, jsonSchema);
            }
        }

        [Test]
        public void GetExampleFiles()
        {
            foreach (var example in _exampleList)
            {
                string json = example.SerializeToJson(true);
                string fileName = $"{example.GetType().Name}_example.json";
                File.WriteAllText(fileName, json);
            }
        }

        [Test]
        public void MessageTypeUnknownTest()
        {
            for (int i = 0; i < 10; i++)
            {
                foreach (var example in _exampleList)
                {
                    // Serialize 
                    string json = example.SerializeToJson(true);

                    Stopwatch sw = new Stopwatch();
                    sw.Start();

                    // Deserialize
                    _jsonHandler.TryParseJson(json, out IVconMessage output);

                    sw.Stop();
                    Console.WriteLine($"{_vconControl.GetType().Name}: {sw.GetUs()} us");

                    // Compare
                    Assert.AreEqual(example.GetType(), output.GetType());
                }
            }
        }

        [Test]
        public void MessageTypeWellknownTest()
        {
            for (int i = 0; i < 100; i++)
            {


                    // Serialize 
                    string json = _vconControl.SerializeToJson(true);

                    Stopwatch sw = new Stopwatch();
                    sw.Start();

                    // Deserialize
                    _jsonHandler.TryParseJson(json, out VconControl output);

                    sw.Stop();
                Console.WriteLine($"{_vconControl.GetType().Name}: {sw.GetUs()} us");

                // Compare
                Assert.AreEqual(_vconControl.GetType(), output.GetType());
            }

        }
    }
}