// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcDialogExecutionLogger.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using Interfaces;

namespace TmfLogging
{
    public static class TcPlcTmfLogger
    {
        private const string LOGGER_NAME        = "PlcLogging"; // Dateiname auf IPC (Datum und Zahl wird noch an den Dateinamen angehängt) Datum_[Komponentennamen (Michael Muehlhaus)]_[Logger_Name]
        private const string MESSAGE_TYPE_KEY   = "MessageType";
        private const string CATEGORY_KEY       = "Category";
        private const string TASKID_KEY         = "TaskId";
        private const string MESSAGEID_KEY      = "MessageId";
        private const string INFORMATION_KEY    = "Information";
        private const string TIMESTAMP_KEY      = "Timestamp";
        private const string PARAMETER1_KEY     = "Parameter1";
        private const string PARAMETER2_KEY     = "Parameter2";
        private const string PARAMETER3_KEY     = "Parameter3";
        private const string PARAMETER4_KEY     = "Parameter4";
        private const string PARAMETER5_KEY     = "Parameter5";
        private const string PARAMETER6_KEY     = "Parameter6";
        private const string PARAMETER7_KEY     = "Parameter7";
        private const string PARAMETER8_KEY     = "Parameter8";
        private const string PARAMETER9_KEY     = "Parameter9";
        private const string PARAMETER10_KEY    = "Parameter10";
        private const string HEADER_VERSION     = "V01.00.00";

        private static readonly TcTmfLogger _tmfLogger;
        private static readonly TcTmfVariableDeclaration _writePlcStatusDeclaration = new TcTmfVariableDeclaration("Plc Status", new ReadOnlyObservableCollection<string>(new ObservableCollection<string>() { MESSAGE_TYPE_KEY, CATEGORY_KEY, TASKID_KEY, MESSAGEID_KEY, INFORMATION_KEY, TIMESTAMP_KEY, PARAMETER1_KEY, PARAMETER2_KEY, PARAMETER3_KEY, PARAMETER4_KEY, PARAMETER5_KEY, PARAMETER6_KEY, PARAMETER7_KEY, PARAMETER8_KEY, PARAMETER9_KEY, PARAMETER10_KEY }));
        private static readonly TcTmfHeader _header = new TcTmfHeader(new ReadOnlyObservableCollection<TcTmfVariableDeclaration>(
                new ObservableCollection<TcTmfVariableDeclaration>()
                                                                                                                                 {
                                                                                                                                     _writePlcStatusDeclaration
                                                                                                                                 }));

        static TcPlcTmfLogger()
        {
            _tmfLogger = new TcTmfLogger(LOGGER_NAME, "PLC");
            _tmfLogger.WriteHeader(_header, HEADER_VERSION);
        }

        public static void EventInit(TiEventLogger tEventLogger)
        {
            _tmfLogger.EventInit(tEventLogger);
        }

        public static void WriteTmfEntry(string messageType, string category, string taskId, string messageId, string information, System.DateTime timestamp, string parameter1, string parameter2, string parameter3, string parameter4, string parameter5, string parameter6, string parameter7, string parameter8, string parameter9, string parameter10 )
        {
            TcTmfVariable plcStatusEntry = new TcTmfVariable(_writePlcStatusDeclaration);
            plcStatusEntry.Values[MESSAGE_TYPE_KEY] = messageType;
            plcStatusEntry.Values[CATEGORY_KEY]     = category;
            plcStatusEntry.Values[TASKID_KEY]       = taskId;
            plcStatusEntry.Values[MESSAGEID_KEY]    = messageId;
            plcStatusEntry.Values[INFORMATION_KEY]  = information;
            plcStatusEntry.Values[TIMESTAMP_KEY]    = timestamp.ToString("yyyyMMddHHmmssFFF");
            plcStatusEntry.Values[PARAMETER1_KEY]   = parameter1;
            plcStatusEntry.Values[PARAMETER2_KEY]   = parameter2;
            plcStatusEntry.Values[PARAMETER3_KEY]   = parameter3;
            plcStatusEntry.Values[PARAMETER4_KEY]   = parameter4;
            plcStatusEntry.Values[PARAMETER5_KEY]   = parameter5;
            plcStatusEntry.Values[PARAMETER6_KEY]   = parameter6;
            plcStatusEntry.Values[PARAMETER7_KEY]   = parameter7;
            plcStatusEntry.Values[PARAMETER8_KEY]   = parameter8;
            plcStatusEntry.Values[PARAMETER9_KEY]   = parameter9;
            plcStatusEntry.Values[PARAMETER10_KEY]  = parameter10;

            _tmfLogger.WriteDataEntry(DateTime.Now, new ReadOnlyObservableCollection<TcTmfVariable>(new ObservableCollection<TcTmfVariable>()
                                                                                                    {
                                                                                                        plcStatusEntry
                                                                                                    }));
        }

        public static void WriteGenericTmfEntry( string messageType, string category, string taskId, string messageId, string information, System.DateTime timestamp, ObservableCollection<string> parameterNames, List<string> parameters, TcTmfVariableDeclaration tVariableDeclaration )
        {
            TcTmfVariable plcStatusEntry = new TcTmfVariable(tVariableDeclaration);
            plcStatusEntry.Values[MESSAGE_TYPE_KEY] = messageType;
            plcStatusEntry.Values[CATEGORY_KEY] = category;
            plcStatusEntry.Values[TASKID_KEY] = taskId;
            plcStatusEntry.Values[MESSAGEID_KEY] = messageId;
            plcStatusEntry.Values[INFORMATION_KEY] = information;
            plcStatusEntry.Values[TIMESTAMP_KEY] = timestamp.ToString("o");

            int index = 0;
            foreach (string value in plcStatusEntry.Values.ValueValues)
            {
                if (value != "")
                {
                    index++;
                }
                else
                {
                    break;
                }
            }
            foreach (string parameter in parameters)
            {
                plcStatusEntry.Values[parameterNames[index]] = parameter;
                index++;
            }
            _tmfLogger.WriteDataEntry(DateTime.Now, new ReadOnlyObservableCollection<TcTmfVariable>(new ObservableCollection<TcTmfVariable>()
                                                                                                    {
                                                                                                        plcStatusEntry
                                                                                                    }));
        }
    }
}
