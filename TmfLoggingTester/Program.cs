using System;
using System.Collections.Generic;
using TmfLogging;
using Vcon;

namespace TmfLoggingTester
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            TcTmfConstants.WriteTmfLoggingFolder(@"c:\Users\haschkt\VconMeasurements\test");

            TcPlcTmfLogger.EventInit(new ConsoleLogger()); // calls the static constructor

            for (int i = 0; i < 10; i++)
            {
                TcPlcTmfLogger.WriteTmfEntry("myMessageType",
                             "myCategory",
                             "myTaskId",
                             "myMessageId",
                             "myInformation",
                             DateTime.Now,
                             "para1",
                             "para2",
                             "para3",
                             "para4",
                             "para5",
                             "para6",
                             "para7",
                             "para8",
                             "para9",
                             "para10");
            }

            TcTmfConstants.WriteTmfComponentName("VCON");
            TcTmfConstants.WriteTmfLoggingFolder(@"c:\Users\haschkt\VconMeasurements");

            DateTime now = DateTime.Now;
            VconTmfLogger logNow = new VconTmfLogger("Measurement01", now.ToFileTime());
            logNow.WriteMeasurementInfo(now.ToFileTime(), "asdf", "asdf", "asdf", "asdf", "asdf");

            List<byte> myList = new List<byte>(){ 1, 2, 3, 4 };

            logNow.WriteObjectDataListEntry(now.ToFileTime(), "asdf", 0x200, 1, 2, now.ToFileTime());
            logNow.WriteBitDataListEntry(now.ToFileTime(), "ujikl", 0x2001, 1, myList, myList, myList, myList, myList, now.ToFileTime());

        }
    }
}
