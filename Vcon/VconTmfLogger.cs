using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TmfLogging;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon.Messages.Async;

namespace Vcon
{
    public class VconTmfLogger
    {
        private const string VARIABLE_MEASUREMENTINFO = "MeasurementInfo";
        private const string MEASUREMENTINFO_PROVIDER = "Provider";
        private const string MEASUREMENTINFO_TYPE = "Type";
        private const string MEASUREMENTINFO_DIRECTION = "Direction";
        private const string MEASUREMENTINFO_SESSIONID = "SessionId";
        private const string MEASUREMENTINFO_MEASUREMENTID = "MeasurementId";
        private const string MEASUREMENTINFO_TIMESTAMP = "Timestamp";

        private const string VARIABLE_OBJECTDATALISTENTRY = "ObjectDataListEntry";
        private const string OBJECTDATALISTENTRY_IDENTIFIERSTRING = "IdentifierString";
        private const string OBJECTDATALISTENTRY_ADDRESS = "Address";
        private const string OBJECTDATALISTENTRY_INDEX = "Index";
        private const string OBJECTDATALISTENTRY_DATA = "Data";
        private const string OBJECTDATALISTENTRY_TIMESTAMP = "Timestamp";

        private const string VARIABLE_BITDATALISTENTRY = "BitDataListEntry";
        private const string BITDATALISTENTRY_ERRORMESSAGE = "ErrorMessage";
        private const string BITDATALISTENTRY_ADDRESS = "Address";
        private const string BITDATALISTENTRY_INDEX = "Index";
        private const string BITDATALISTENTRY_TOGGLE = "Toggle";
        private const string BITDATALISTENTRY_CLEAR = "Clear";
        private const string BITDATALISTENTRY_SET = "Set";
        private const string BITDATALISTENTRY_READ = "Read";
        private const string BITDATALISTENTRY_READRESULT = "ReadResult";
        private const string BITDATALISTENTRY_TIMESTAMP = "Timestamp";

        private const string HEADER_VERSION = "V00.01.00";

        private readonly TcTmfLogger _tmfLogger;
        private static readonly TcTmfVariableDeclaration MeasurementInfoVariableDeclaration;
        private static readonly TcTmfVariableDeclaration ObjectDataListEntryVariableDeclaration;
        private static readonly TcTmfVariableDeclaration BitDataListEntryVariableDeclaration;
        private static readonly TcTmfHeader _tmfHeader;

        static VconTmfLogger()
        {
            List<string> measurementInfoValues = new List<string> { MEASUREMENTINFO_PROVIDER, MEASUREMENTINFO_TYPE, MEASUREMENTINFO_DIRECTION, MEASUREMENTINFO_SESSIONID, MEASUREMENTINFO_MEASUREMENTID, MEASUREMENTINFO_TIMESTAMP };
            Debug.Assert(measurementInfoValues.Count == 6);
            MeasurementInfoVariableDeclaration = new TcTmfVariableDeclaration(VARIABLE_MEASUREMENTINFO, new ReadOnlyObservableCollection<string>(new ObservableCollection<string>(measurementInfoValues)));

            List<string> objectDataListEntryValues = new List<string> { OBJECTDATALISTENTRY_IDENTIFIERSTRING, OBJECTDATALISTENTRY_ADDRESS, OBJECTDATALISTENTRY_INDEX, OBJECTDATALISTENTRY_DATA, OBJECTDATALISTENTRY_TIMESTAMP };
            Debug.Assert(objectDataListEntryValues.Count == 5);
            ObjectDataListEntryVariableDeclaration = new TcTmfVariableDeclaration(VARIABLE_OBJECTDATALISTENTRY, new ReadOnlyObservableCollection<string>(new ObservableCollection<string>(objectDataListEntryValues)));

            List<string> bitDataListEntryValues = new List<string> { BITDATALISTENTRY_ERRORMESSAGE, BITDATALISTENTRY_ADDRESS, BITDATALISTENTRY_INDEX, BITDATALISTENTRY_TOGGLE, BITDATALISTENTRY_CLEAR, BITDATALISTENTRY_SET, BITDATALISTENTRY_READ, BITDATALISTENTRY_READRESULT, BITDATALISTENTRY_TIMESTAMP };
            Debug.Assert(bitDataListEntryValues.Count == 9);
            BitDataListEntryVariableDeclaration = new TcTmfVariableDeclaration(VARIABLE_BITDATALISTENTRY, new ReadOnlyObservableCollection<string>(new ObservableCollection<string>(bitDataListEntryValues)));

            List<TcTmfVariableDeclaration> variables = new List<TcTmfVariableDeclaration> { MeasurementInfoVariableDeclaration, ObjectDataListEntryVariableDeclaration, BitDataListEntryVariableDeclaration };
            Debug.Assert(variables.Count == 3);
            _tmfHeader = new TcTmfHeader(new ReadOnlyObservableCollection<TcTmfVariableDeclaration>(new ObservableCollection<TcTmfVariableDeclaration>(variables)));
        }

        public TcTmfLogger GetLogger()
        {
            return _tmfLogger;
        }

        public VconTmfLogger(string measurementId, Int64 timestamp)
        {
            DateTime time = DateTime.FromFileTime(timestamp);
            _tmfLogger = new TcTmfLogger($"{measurementId}-{time.ToString("yyyyMMddhhmmssfff")}", "VCON");
            _tmfLogger.WriteHeader(_tmfHeader, HEADER_VERSION);
        }

        public void WriteMeasurementInfo(Int64 fileTimestamp, string provider, string type, string direction, string sessionId, string measurementId)
        {
            TcTmfVariable tmfVariable = new TcTmfVariable(MeasurementInfoVariableDeclaration);
            tmfVariable.Values[MEASUREMENTINFO_PROVIDER] = provider;
            tmfVariable.Values[MEASUREMENTINFO_TYPE] = type;
            tmfVariable.Values[MEASUREMENTINFO_DIRECTION] = direction;
            tmfVariable.Values[MEASUREMENTINFO_SESSIONID] = sessionId;
            tmfVariable.Values[MEASUREMENTINFO_MEASUREMENTID] = measurementId;
            tmfVariable.Values[MEASUREMENTINFO_TIMESTAMP] = DateTime.FromFileTime(fileTimestamp).ToString("yyyyMMddhhmmssfff");
            _tmfLogger.WriteDataEntry(DateTime.FromFileTime(fileTimestamp), new ReadOnlyObservableCollection<TcTmfVariable>(new ObservableCollection<TcTmfVariable>(){ tmfVariable }));
        }

        public void WriteObjectDataListEntry(Int64 fileTimestamp, string identifierString, UInt16 addess, byte index, UInt32 data, Int64 timestamp)
        {
            TcTmfVariable tmfVariable = new TcTmfVariable(ObjectDataListEntryVariableDeclaration);
            tmfVariable.Values[OBJECTDATALISTENTRY_IDENTIFIERSTRING] = identifierString;
            tmfVariable.Values[OBJECTDATALISTENTRY_ADDRESS] = addess.ToString();
            tmfVariable.Values[OBJECTDATALISTENTRY_INDEX] = index.ToString();
            tmfVariable.Values[OBJECTDATALISTENTRY_DATA] = data.ToString();
            tmfVariable.Values[OBJECTDATALISTENTRY_TIMESTAMP] = timestamp.ToString(); // DateTime.FromFileTime(timestamp).ToString("yyyyMMddhhmmssfff");
            _tmfLogger.WriteDataEntry(DateTime.FromFileTime(fileTimestamp), new ReadOnlyObservableCollection<TcTmfVariable>(new ObservableCollection<TcTmfVariable>() { tmfVariable }));
        }

        public void WriteBitDataListEntry(Int64 fileTimestamp, string errormessage, UInt16 address, byte index, List<byte> toggle, List<byte> clear, List<byte> set, List<byte> read, List<byte> readResult, Int64 timestamp)
        {
            TcTmfVariable tmfVariable = new TcTmfVariable(BitDataListEntryVariableDeclaration);
            tmfVariable.Values[BITDATALISTENTRY_ERRORMESSAGE] = errormessage;
            tmfVariable.Values[BITDATALISTENTRY_ADDRESS] = address.ToString();
            tmfVariable.Values[BITDATALISTENTRY_INDEX] = index.ToString();
            tmfVariable.Values[BITDATALISTENTRY_TOGGLE] = ToStringList(toggle);
            tmfVariable.Values[BITDATALISTENTRY_CLEAR] = ToStringList(clear);
            tmfVariable.Values[BITDATALISTENTRY_SET] = ToStringList(set);
            tmfVariable.Values[BITDATALISTENTRY_READ] = ToStringList(read);
            tmfVariable.Values[BITDATALISTENTRY_READRESULT] = ToStringList(readResult);
            tmfVariable.Values[BITDATALISTENTRY_TIMESTAMP] = timestamp.ToString(); // DateTime.FromFileTime(timestamp).ToString("yyyyMMddhhmmssfff");
            _tmfLogger.WriteDataEntry(DateTime.FromFileTime(fileTimestamp), new ReadOnlyObservableCollection<TcTmfVariable>(new ObservableCollection<TcTmfVariable>() { tmfVariable }));
        }

        private static string ToStringList(List<byte> list)
        {
            return "[ " + list.ToArray().GetStringRepresentationDec() + " ]";
        }

        public static void WriteTmfFile(MeasurementDataAsync measurementDataAsync)
        {
            VconTmfLogger myLogger = new VconTmfLogger(measurementDataAsync.MeasurementId, measurementDataAsync.Timestamp);

            Log.Information($"{TcTmfConstants.TMF_LOGGING_DIRECTORY_PATH}");
            Log.Information($"{myLogger.GetLogger().GetFullPath()}");

            myLogger.WriteMeasurementInfo(measurementDataAsync.Timestamp,
                                          measurementDataAsync.Header.Provider,
                                          measurementDataAsync.Header.Type,
                                          measurementDataAsync.Header.Direction,
                                          measurementDataAsync.Header.SessionId,
                                          measurementDataAsync.MeasurementId);

            foreach(var item in measurementDataAsync.ObjectDataList)
            {
                myLogger.WriteObjectDataListEntry(measurementDataAsync.Timestamp,
                                                  item.ObjectAccess.IdentifierString,
                                                  item.ObjectAccess.Address,
                                                  item.ObjectAccess.Index,
                                                  item.ObjectAccess.Data,
                                                  item.Timestamp);
            }

            Log.Information("Done1");

            foreach (var item in measurementDataAsync.BitDataList)
            {
                myLogger.WriteBitDataListEntry(measurementDataAsync.Timestamp,
                                               item.BitAccess.ErrorMessage,
                                               item.BitAccess.Address, 
                                               item.BitAccess.Index,
                                               item.BitAccess.Toggle,
                                               item.BitAccess.Clear,
                                               item.BitAccess.Set,
                                               item.BitAccess.Read,
                                               item.BitAccess.ReadResult,
                                               item.Timestamp);
            }

            Log.Information("Done2");
        }
    }
}
