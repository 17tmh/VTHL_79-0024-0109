using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.NUnitTests
{
    public class JsonHandlerTest
    {
        JsonToObjectConverter _jsonHandler;
        List<IVconMessage> _exampleList;

        // Start test messages //
        ControlAndStatusRequest controlAndStatusRequest;
        ControlAndStatusResponse controlAndStatusResponse;
        ObjectRequest objectRequest;
        ObjectResponse objectResponse;
        BitRequest bitRequest;
        BitResponse bitResponse;
        ObjectSubscribeRequest objectSubscribeRequest;
        BitSubscribeRequest bitSubscribeRequest;
        SubscribeResponse subscribeResponse;
        MeasurementRequest measurementRequest;
        MeasurementResponse measurementResponse;
        MeasurementDataAsync measurementDataAsync;
        SubscriptionDataAsync subscriptionDataAsync;
        UnsubscribeRequest unsubscribeRequest;
        UnsubscribeResponse unsubscribeResponse;
        // End test messages //

        [SetUp]
        public void Setup()
        {
            _jsonHandler = new JsonToObjectConverter();
            _exampleList = new List<IVconMessage>();

            string sessionId = "TestSession";

            controlAndStatusRequest = new ControlAndStatusRequest(sessionId, "1.2.3", true, 500);
            controlAndStatusResponse = new ControlAndStatusResponse(sessionId, "3.4.5", 1000, new List<string>() { "a", "b", "c" },
                                                                                              new List<string>() { "a", "b" },
                                                                                              new List<string>() { "sdfsdf" },
                                                                                              new List<string>() { "fsdfsdf" },
                                                                                              new List<string>() { "asdfasdf" },
                                                                                              1);

            _exampleList.Add(controlAndStatusRequest);
            _exampleList.Add(controlAndStatusResponse);

            ObjectAccess requestObjectAccess1 = new ObjectAccess(ObjectAccess.IdentifierRead, 0x2000, 0, 0);
            ObjectAccess requestObjectAccess2 = new ObjectAccess(ObjectAccess.IdentifierWriteByte, 0x2000, 0, 12);
            ObjectAccess requestObjectAccess3 = new ObjectAccess(ObjectAccess.IdentifierWriteDoubleWord, 0x2000, 0, 0x123455);

            ObjectAccess responseObjectAccess1 = new ObjectAccess(ObjectAccess.IdentifierSuccessReadWord, 0x2000, 123, 0x1231);
            ObjectAccess responseObjectAccess2 = new ObjectAccess(ObjectAccess.IdentifierSuccessReadWord, 0x2000, 0, 0x12);
            ObjectAccess responseObjectAccess3 = new ObjectAccess(ObjectAccess.IdentifierError, 0x2000, 0, 0);

            ObjectData objectData1 = new ObjectData(responseObjectAccess1, DateTime.Now.ToFileTime());
            ObjectData objectData2 = new ObjectData(responseObjectAccess2, DateTime.Now.ToFileTime());
            ObjectData objectData3 = new ObjectData(responseObjectAccess3, DateTime.Now.ToFileTime());

            objectRequest = new ObjectRequest(sessionId, requestObjectAccess1);
            objectResponse = new ObjectResponse(sessionId, objectData1);

            _exampleList.Add(objectRequest);
            _exampleList.Add(objectResponse);

            BitAccess requestBitAccess1 = new BitAccess("", 0x1234, 1,
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1 });
            BitAccess requestBitAccess2 = new BitAccess("", 0x1234, 2,
                new List<Byte>() { 4,5,6,7},
                new List<Byte>() { 8,9 },
                new List<Byte>() { },
                new List<Byte>() { 31 },
                new List<Byte>());
            BitAccess requestBitAccess3 = new BitAccess("", 0x1234, 3,
                new List<Byte>() {0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16 },
                new List<Byte>() { 20,21 },
                new List<Byte>() { 6 },
                new List<Byte>() { 13,31 },
                new List<Byte>());

            BitAccess responseBitAccess1 = new BitAccess("", 0x1234, 1,
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 0, 1, 0 });
            BitAccess responseBitAccess2 = new BitAccess(BitAccess.ErrorHs4Communication, 0x1234, 1,
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 0, 1, 0 });
            BitAccess responseBitAccess3 = new BitAccess(BitAccess.ErrorBitNumberTooBig, 0x1234, 1,
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 1, 2, 3 },
                new List<Byte>() { 0, 1, 0 });

            BitData bitData1 = new BitData(responseBitAccess1, DateTime.Now.ToFileTime());
            BitData bitData2 = new BitData(responseBitAccess2, DateTime.Now.ToFileTime());
            BitData bitData3 = new BitData(responseBitAccess3, DateTime.Now.ToFileTime());

            bitRequest = new BitRequest(sessionId, requestBitAccess1);
            bitResponse = new BitResponse(sessionId, bitData1);

            _exampleList.Add(bitRequest);
            _exampleList.Add(bitResponse);

            objectSubscribeRequest = new ObjectSubscribeRequest(sessionId, new ObjectSubcribeAccess(requestObjectAccess1, 100));
            bitSubscribeRequest = new BitSubscribeRequest(sessionId, new BitSubscribeAccess(requestBitAccess1, 200));

            _exampleList.Add(objectSubscribeRequest);
            _exampleList.Add(bitSubscribeRequest);

            subscribeResponse = new SubscribeResponse(sessionId, true,  "", "NewSubscription_01");

            _exampleList.Add(subscribeResponse);

            ObjectMeasurementAccess objectMeasurementAccess1 = new ObjectMeasurementAccess(requestObjectAccess1, startInMs: 0, durationInMs: 0, periodInMs: 0);
            ObjectMeasurementAccess objectMeasurementAccess2 = new ObjectMeasurementAccess(requestObjectAccess2, 10, 123, 4);
            ObjectMeasurementAccess objectMeasurementAccess3 = new ObjectMeasurementAccess(requestObjectAccess3, 98, 10, 5423);
            BitMeasurementAccess bitMeasurementAccess1 = new BitMeasurementAccess(requestBitAccess1, 1, 2, 3);
            BitMeasurementAccess bitMeasurementAccess2 = new BitMeasurementAccess(requestBitAccess2, 4, 5, 6);
            BitMeasurementAccess bitMeasurementAccess3 = new BitMeasurementAccess(requestBitAccess3, 7, 8, 9);

            measurementRequest = new MeasurementRequest(sessionId, "MyMeasurement", false,
                new List<ObjectMeasurementAccess>() { objectMeasurementAccess1, objectMeasurementAccess2 , objectMeasurementAccess3 },
                new List<BitMeasurementAccess>() { bitMeasurementAccess1, bitMeasurementAccess2, bitMeasurementAccess3 }
                );

            _exampleList.Add(measurementRequest);

            measurementResponse = new MeasurementResponse(sessionId, true, "", "test");

            _exampleList.Add(measurementResponse);

            measurementDataAsync = new MeasurementDataAsync(Header.DirectionFromVconToListener, sessionId, "AnotherMeasurement", DateTime.Now.ToFileTime(),
             new List<ObjectData>() { objectData1, objectData2, objectData3 },
             new List<BitData>() { bitData1, bitData2, bitData3 });

            _exampleList.Add(measurementDataAsync);

            ObjectDataPlusSubscriptionId objectDataPlusSubscriptionId1 = new ObjectDataPlusSubscriptionId(responseObjectAccess1, DateTime.Now.ToFileTime(), "subscription_01");
            ObjectDataPlusSubscriptionId objectDataPlusSubscriptionId2 = new ObjectDataPlusSubscriptionId(responseObjectAccess2, DateTime.Now.ToFileTime(), "subscription_02");
            ObjectDataPlusSubscriptionId objectDataPlusSubscriptionId3 = new ObjectDataPlusSubscriptionId(responseObjectAccess3, DateTime.Now.ToFileTime(), "subscription_03");

            BitDataPlusSubscriptionId bitDataPlusSubscriptionId1 = new BitDataPlusSubscriptionId(responseBitAccess1, DateTime.Now.ToFileTime(), "subscription_10");
            BitDataPlusSubscriptionId bitDataPlusSubscriptionId2 = new BitDataPlusSubscriptionId(responseBitAccess2, DateTime.Now.ToFileTime(), "subscription_11");
            BitDataPlusSubscriptionId bitDataPlusSubscriptionId3 = new BitDataPlusSubscriptionId(responseBitAccess3, DateTime.Now.ToFileTime(), "subscription_12");

            subscriptionDataAsync = new SubscriptionDataAsync(sessionId,
                new List<ObjectDataPlusSubscriptionId>() { objectDataPlusSubscriptionId1, objectDataPlusSubscriptionId2, objectDataPlusSubscriptionId3 },
                new List<BitDataPlusSubscriptionId>() { bitDataPlusSubscriptionId1, bitDataPlusSubscriptionId2, bitDataPlusSubscriptionId3 });

            _exampleList.Add(subscriptionDataAsync);

            unsubscribeRequest = new UnsubscribeRequest(sessionId, "TryUnsubscribeThis");
            unsubscribeResponse = new UnsubscribeResponse(sessionId, true, "", "UnsubscribedThis");

            _exampleList.Add(unsubscribeRequest);
            _exampleList.Add(unsubscribeResponse);
        }

        [Test]
        public void GetSchemaFiles()
        {
            foreach (var type in _jsonHandler.GetTypesArray())
            {
                string jsonSchema = _jsonHandler.GetJsonSchemaByType(type);
                Directory.CreateDirectory("GetSchemaFiles");
                string fileName = $"GetSchemaFiles/{type.Name}_schema.json";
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

                    // Compare types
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
                string json = controlAndStatusRequest.SerializeToJson(true);

                Stopwatch sw = new Stopwatch();
                sw.Start();

                // Deserialize
                _jsonHandler.TryParseJson(json, out ControlAndStatusRequest output);

                sw.Stop();
                Console.WriteLine($"{output.GetType().Name}: {sw.GetUs()} us");

                // Compare
                Assert.AreEqual(controlAndStatusRequest.GetType(), output.GetType());
            }
        }
    }
}