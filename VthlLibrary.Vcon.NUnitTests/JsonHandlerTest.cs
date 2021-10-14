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

        ControlAndStatusRequest controlAndStatusRequest;
        ControlAndStatusResponse controlAndStatusResponse;
        ObjectRequest objectRequest;
        ObjectResponse objectResponse;
        ObjectSubscribeRequest objectSubscribeRequest;
        SubscribeResponse subscribeResponse;
        SubscriptionDataAsync subscriptionDataAsync;
        UnsubscribeRequest unsubscribeRequest;
        UnsubscribeResponse unsubscribeResponse;

        [SetUp]
        public void Setup()
        {
            _jsonHandler = new JsonHandler();

            _exampleList = new List<IVconMessage>();

            string sessionId = "TestSession";
            string version = "TestVersion";

            ObjectAccess readObjectAccess = new ObjectAccess(ObjectAccess.IdentifierRead, 0x2000, 0, 0);
            ObjectAccess successReadWordObjectAccess = new ObjectAccess(ObjectAccess.IdentifierSuccessReadWord, 0x2000, 0, 0x1234);

            ObjectData objectData = new ObjectData(successReadWordObjectAccess, DateTime.Now.ToFileTime());

            objectRequest = new ObjectRequest(sessionId, readObjectAccess);
            objectResponse = new ObjectResponse(sessionId, objectData);

            _exampleList.Add(objectRequest);
            _exampleList.Add(objectResponse);

        }

        [Test]
        public void GetSchemaFiles()
        {
            foreach (var type in _jsonHandler.GetTypesArray())
            {
                string jsonSchema = _jsonHandler.GetJsonSchema(type);
                string fileName;
                Directory.CreateDirectory("GetSchemaFiles");
                fileName = $"GetSchemaFiles/{type.Name}_schema.json";
                File.WriteAllText(fileName, jsonSchema);
            }
        }

        [Test]
        public void GetExampleFiles()
        {
            foreach (var example in _exampleList)
            {
                string json = example.SerializeToJson(true);
                Directory.CreateDirectory("GetExampleFiles");
                string fileName = $"GetExampleFiles/{example.GetType().Name}_example.json";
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
                    string json = example.SerializeToJson();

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

        //[Test]
        //public void MessageTypeWellknownTest()
        //{
        //    for (int i = 0; i < 100; i++)
        //    {
        //            // Serialize 
        //            string json = _vconControl.SerializeToJson(true);

        //            Stopwatch sw = new Stopwatch();
        //            sw.Start();

        //            // Deserialize
        //            _jsonHandler.TryParseJson(json, out ControlAndStatusRequest output);

        //            sw.Stop();
        //        Console.WriteLine($"{output.GetType().Name}: {sw.GetUs()} us");

        //        // Compare
        //        Assert.AreEqual(_vconControl.GetType(), output.GetType());
        //    }

        //}
    }
}