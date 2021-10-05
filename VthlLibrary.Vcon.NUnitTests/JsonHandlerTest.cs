using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.NUnitTests
{
    public class JsonHandlerTest
    {
        JsonHandler _jsonHandler;

        List<IVconMessage> _exampleList = new List<IVconMessage>();

        ControlAndStatusRequest _vconControl;
        ControlAndStatusResponse _vconStatus;
        ObjectRequest _vconDirectRequest;
        ObjectResponse _vconDirectResponse;
        ObjectSubscribeRequest _vconSubscribeRequest;
        SubscribeResponse _vconSubscribeResponse;
        SubscriptionDataAsync _vconPeriodicData;
        UnsubscribeRequest _vconUnsubscribeRequest;
        UnsubscribeResponse _vconUnsubscribeResponse;

        [SetUp]
        public void Setup()
        {
            _jsonHandler = new JsonHandler();

            _exampleList = new List<IVconMessage>();

            string sesssionId = "TestSession";
            string version = "TestVersion";

            _vconControl = new ControlAndStatusRequest(true, true, 100);
            _vconStatus = new ControlAndStatusResponse(version, new List<UInt32>());
            _vconDirectRequest = new ObjectRequest(new ObjectAccess(ObjectAccess.IdentifierRead, 0x2000, 0, 0));
            _vconDirectResponse = new ObjectResponse(sesssionId, new ObjectAccess(ObjectAccess.IdentifierSuccessReadWord, 6, 7, 8), 1234567890);
            _vconSubscribeRequest = new ObjectSubscribeRequest(new ObjectAccess(ObjectAccess.IdentifierRead, 0x2000, 0, 0), 100);
            _vconSubscribeResponse = new SubscribeResponse(sesssionId, true, "none", 1);

            var list = new List<ObjectDataPlusSubscriptionId>();
            list.Add(new ObjectDataPlusSubscriptionId(new ObjectAccess(ObjectAccess.IdentifierSuccessReadByte, 1, 2, 3), DateTime.Now.ToFileTime(), 123));
            list.Add(new ObjectDataPlusSubscriptionId(new ObjectAccess(ObjectAccess.IdentifierSuccessWrite, 1, 2, 3), DateTime.Now.ToFileTime(), 123));
            list.Add(new ObjectDataPlusSubscriptionId(new ObjectAccess(ObjectAccess.IdentifierSuccessReadByte, 1, 2, 3), DateTime.Now.ToFileTime(), 123));

            _vconPeriodicData = new SubscriptionDataAsync(sesssionId, list);
            _vconUnsubscribeRequest = new UnsubscribeRequest(1);
            _vconUnsubscribeResponse = new UnsubscribeResponse(sesssionId, true, "none", 1);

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
                    Console.WriteLine($"{output.GetType().Name}: {sw.GetUs()} us");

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
                    _jsonHandler.TryParseJson(json, out ControlAndStatusRequest output);

                    sw.Stop();
                Console.WriteLine($"{output.GetType().Name}: {sw.GetUs()} us");

                // Compare
                Assert.AreEqual(_vconControl.GetType(), output.GetType());
            }

        }
    }
}