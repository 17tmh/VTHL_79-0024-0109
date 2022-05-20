// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcTmfLogger.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace TmfLogging
{
    public class TcTmfLogger
    {
        #region fields

        private readonly string _componentShortcut;
        private readonly string _loggerName;
        private readonly string _logFileMatchString;
        private readonly FileInfo _originalFileInfo;
        private TcTmfHeader _header;
        private int _fileVersion;
        private TiEventLogger _eventLog;

        #endregion fields

        #region constructors

        public string GetFullPath()
        {
            return _originalFileInfo.FullName;
        }

        public void EventInit(TiEventLogger tEventLogger)
        {
            _eventLog = tEventLogger;
        }

        public TcTmfLogger(string loggerName, string componentShortcut)
        {
            _loggerName = loggerName;
            _componentShortcut = componentShortcut;

            if (string.IsNullOrEmpty(_loggerName) || string.IsNullOrWhiteSpace(_loggerName))
            {
                // Bug: _eventLog will always be null here!
                _eventLog.SendException(new ArgumentException($"{nameof(_loggerName)} must not be empty, white space or null."));
            }

            _logFileMatchString = $"{DateTime.Now.ToUniversalTime().Date:yyyyMMdd}_{_componentShortcut}_{_loggerName}";
            TmfFileInfo = new FileInfo($"{TcTmfConstants.TMF_LOGGING_DIRECTORY_PATH}/{_logFileMatchString}.csv");
            _originalFileInfo = TmfFileInfo;

            // Create TMF directory
            DirectoryInfo tmfDirectory = TmfFileInfo.Directory;
            if (tmfDirectory != null && !tmfDirectory.Exists)
            {
                tmfDirectory.Create();
            }

            //InternalLogFileInfo = new FileInfo($"{TcTmfConstants.INTERNAL_TMF_LOGGING_DIRECTORY_PATH}\\{_loggerName}.csv");

            //// Create internal directory
            //DirectoryInfo internalDirectory = InternalLogFileInfo.Directory;
            //if (internalDirectory != null && !internalDirectory.Exists)
            //{
            //    internalDirectory.Create();
            //}
        }

        #endregion constructors

        #region properties

        public FileInfo TmfFileInfo { get; private set; }
        //public FileInfo InternalLogFileInfo { get; private set; }

        #endregion properties

        #region methods

        public void WriteHeader(TcTmfHeader header, string headerVersion)
        {
            if (header != null
                && TcTmfHeader.CheckIfHeaderIsLonger(TmfFileInfo.FullName, header) == true)
            {
                _header = header;

                // Write TMF file
                if (TcTmfHeader.GetLastTmfHeader(TmfFileInfo.FullName, out TcTmfHeader parsedTmfHeader) && Equals(_header, parsedTmfHeader))
                {
                    if (_eventLog != null)
                    {
                        _eventLog.WriteEntry(GetAppName() + " TMF-Header for {TmfFileInfo.FullName} is already defined.", EventLogLevel.Information);
                    }
                    //TcLog.Info(TcGeneralConstant.LOG_CATEGORY, $"TMF-Header for {TmfFileInfo.FullName} is already defined.");
                }
                else
                {
                    try
                    {
                        RenameAndRestrictFileCount();
                        using (StreamWriter file = new StreamWriter(TmfFileInfo.FullName, true, Encoding.ASCII))
                        {
                            foreach (string line in _header.ToHeaderLines(_originalFileInfo.FullName, _fileVersion, string.IsNullOrEmpty(headerVersion) ? "N/A" : headerVersion))
                            {
                                file.WriteLine(line);
                            }
                        }
                    }
                    catch (IOException)
                    {
                        if (_eventLog != null)
                        {
                            _eventLog.WriteEntry(GetAppName() + " File access error for file: '{TmfFileInfo.FullName}'.", EventLogLevel.Error);
                        }
                        //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"File access error for file: '{TmfFileInfo.FullName}'.");
                    }
                }

                //if (InternalLogFileInfo != null)
                //{
                //    // Write internal log file
                //    if (TcTmfHeader.GetLastTmfHeader(InternalLogFileInfo.FullName, out TcTmfHeader parsedInternalHeader) && Equals(_header, parsedInternalHeader))
                //    {
                //        if (_eventLog != null)
                //        {
                //            _eventLog.WriteEntry(GetAppName() + " TMF-Header for {InternalLogFileInfo.FullName} is already defined.", EventLogLevel.Information);
                //        }
                //        //TcLog.Info(TcGeneralConstant.LOG_CATEGORY, $"TMF-Header for {InternalLogFileInfo.FullName} is already defined.");
                //    }
                //    else
                //    {
                //        try
                //        {
                //            using (StreamWriter file = new StreamWriter(InternalLogFileInfo.FullName, true, Encoding.ASCII))
                //            {
                //                foreach (string line in _header.ToHeaderLines(_originalFileInfo.FullName, 0, string.IsNullOrEmpty(headerVersion) ? "N/A" : headerVersion))
                //                {
                //                    file.WriteLine(line);
                //                }
                //            }
                //        }
                //        catch (IOException)
                //        {
                //            if (_eventLog != null)
                //            {
                //                _eventLog.WriteEntry(GetAppName() + " File access error for file: '{InternalLogFileInfo.FullName}'.", EventLogLevel.Error);
                //            }
                //            //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"File access error for file: '{InternalLogFileInfo.FullName}'.");
                //        }
                //    }
                //}
            }
        }

        public void WriteDataEntry(DateTime timestamp, ReadOnlyObservableCollection<TcTmfVariable> variables)
        {
            RenameAndRestrictFileCount();
            if (_header == null)
            {
                // HINT TW514bn [20200831]: Removing the if will slow down performance but will write header if it would be necessary
                _header = TcTmfHeader.GetLastTmfHeader(TmfFileInfo.FullName, out TcTmfHeader header)
                              ? header
                              : new TcTmfHeader(new ReadOnlyObservableCollection<TcTmfVariableDeclaration>(new ObservableCollection<TcTmfVariableDeclaration>()));
            }

            FixHeaderIfRequired(variables);

            // Create variable from declaration
            ObservableCollection<TcTmfVariable> correctVariables = new ObservableCollection<TcTmfVariable>();
            foreach (TcTmfVariable tmfVariable in variables)
            {
                TcTmfVariableDeclaration tmfVariableDeclaration = _header.VariableDeclarations.FirstOrDefault(x => x.VariableName == tmfVariable.VariableName);
                if (tmfVariableDeclaration != null)
                {
                    TcTmfVariable declaredTmfVariable = new TcTmfVariable(tmfVariableDeclaration);
                    foreach (string valueName in tmfVariable.ValueNames)
                    {
                        declaredTmfVariable.Values[valueName] = tmfVariable.Values[valueName];
                    }

                    correctVariables.Add(declaredTmfVariable);
                }
            }

            // Write TMF file
            try
            {
                using (StreamWriter file = new StreamWriter(TmfFileInfo.FullName, true, Encoding.ASCII))
                {
                    foreach (TcTmfVariable variable in correctVariables)
                    {
                        file.WriteLine(variable.ToDataEntryLine(timestamp, _header.ValueCount));
                    }
                }
            }
            catch (IOException)
            {
                if (_eventLog != null)
                {
                    _eventLog.WriteEntry(GetAppName() + " File access error for file: '{TmfFileInfo.FullName}'.", EventLogLevel.Error);
                }
                //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"File access error for file: '{TmfFileInfo.FullName}'.");
            }

            //if (InternalLogFileInfo != null)
            //{
            //    // Write internal log file
            //    try
            //    {
            //        using (StreamWriter file = new StreamWriter(InternalLogFileInfo.FullName, true, Encoding.ASCII))
            //        {
            //            foreach (TcTmfVariable variable in correctVariables)
            //            {
            //                file.WriteLine(variable.ToDataEntryLine(timestamp, _header.ValueCount));
            //            }
            //        }
            //    }
            //    catch (IOException)
            //    {
            //        if (_eventLog != null)
            //        {
            //            _eventLog.WriteEntry(GetAppName() + " File access error for file: '{InternalLogFileInfo.FullName}'.", EventLogLevel.Error);
            //        }
            //        //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"File access error for file: '{InternalLogFileInfo.FullName}'.");
            //    }
            //}
        }

        private void FixHeaderIfRequired(ReadOnlyObservableCollection<TcTmfVariable> variables)
        {
            bool hasUndeclaredVariables = false;
            ObservableCollection<TcTmfVariableDeclaration> fixedVariableDeclarations;
            if (_header != null)
            {
                fixedVariableDeclarations = new ObservableCollection<TcTmfVariableDeclaration>(_header.VariableDeclarations);
                foreach (TcTmfVariable tmfVariable in variables)
                {
                    TcTmfVariableDeclaration declaration = fixedVariableDeclarations.FirstOrDefault(x => x.VariableName == tmfVariable.VariableName);
                    if (declaration == null)
                    {
                        hasUndeclaredVariables = true;
                        fixedVariableDeclarations.Add(new TcTmfVariableDeclaration(tmfVariable.VariableName, tmfVariable.ValueNames));
                    }
                    else
                    {
                        bool hasUndeclaredVariablesValueNames = !tmfVariable.ValueNames.All(x => declaration.ValueNames.Contains(x));
                        if (hasUndeclaredVariablesValueNames)
                        {
                            hasUndeclaredVariables = true;
                            TcTmfVariableDeclaration fixedDeclaration = new TcTmfVariableDeclaration(tmfVariable.VariableName, tmfVariable.ValueNames);
                            fixedVariableDeclarations.Remove(declaration);
                            fixedVariableDeclarations.Add(fixedDeclaration);
                        }
                    }
                }
            }
            else
            {
                hasUndeclaredVariables = true;
                fixedVariableDeclarations = new ObservableCollection<TcTmfVariableDeclaration>(variables.Select(x => x as TcTmfVariableDeclaration));
            }

            if (hasUndeclaredVariables)
            {
                WriteHeader(new TcTmfHeader(new ReadOnlyObservableCollection<TcTmfVariableDeclaration>(fixedVariableDeclarations)), "Header fixed");
            }
        }

        private void RenameAndRestrictFileCount()
        {
            string fileNameDateString = TmfFileInfo.Name.Split('_')[0];
            if (DateTime.TryParseExact(fileNameDateString, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fileNameDate))
            {
                if (fileNameDate.Date != DateTime.Now.Date)
                {
                    TmfFileInfo = new FileInfo($"{TmfFileInfo.Directory}\\{DateTime.Now.ToUniversalTime().Date:yyyyMMdd}_{_componentShortcut}_{_loggerName}.csv");
                    if (_eventLog != null)
                    {
                        _eventLog.WriteEntry(GetAppName() + " Use a new log file (new date): {TmfFileInfo.FullName}", EventLogLevel.Information);
                    }
                    //TcLog.Info(TcGeneralConstant.LOG_CATEGORY, $"Use a new log file (new date): {TmfFileInfo.FullName}");
                    DeleteOldFiles();
                }
                else
                {
                    // Check file size
                    TmfFileInfo.Refresh();
                    if (TmfFileInfo.Exists && TmfFileInfo.Length >= TcTmfConstants.MAX_FILE_SIZE)
                    {
                        DirectoryInfo tmfDirectoryInfo = TmfFileInfo.Directory;
                        if (tmfDirectoryInfo != null)
                        {
                            // Get new file name
                            int maxFileNumber = 0;
                            foreach (FileInfo logFile in tmfDirectoryInfo.GetFiles().Where(x => x.Name.Contains(_logFileMatchString)))
                            {
                                string fileNumberString = logFile.Name.Split('_').Last().Replace(logFile.Extension, string.Empty);
                                if (!string.IsNullOrEmpty(fileNumberString))
                                {
                                    if (int.TryParse(fileNumberString, out int fileNumber))
                                    {
                                        if (fileNumber > maxFileNumber)
                                        {
                                            maxFileNumber = fileNumber;
                                        }
                                    }
                                }
                            }

                            _fileVersion = maxFileNumber++;
                            TmfFileInfo = new FileInfo($"{TmfFileInfo.DirectoryName}\\{_logFileMatchString}_{maxFileNumber}.csv");
                            if (_eventLog != null)
                            {
                                _eventLog.WriteEntry(GetAppName() + " Use a new log file (max file size): {TmfFileInfo.FullName}", EventLogLevel.Information);
                            }
                            //TcLog.Info(TcGeneralConstant.LOG_CATEGORY, $"Use a new log file (max file size): {TmfFileInfo.FullName}");
                            DeleteOldFiles();
                        }
                    }
                }
            }
            else
            {
                if (_eventLog != null)
                {
                    _eventLog.WriteEntry(GetAppName() + " Error while parsing filename {TmfFileInfo.FullName}. Could not parse date.", EventLogLevel.Error);
                }
                //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"Error while parsing filename {TmfFileInfo.FullName}. Could not parse date.");
                TmfFileInfo = new FileInfo($"{TmfFileInfo.Directory}\\{DateTime.Now.ToUniversalTime().Date:yyyyMMdd}_{_componentShortcut}_{_loggerName}.csv");
                if (_eventLog != null)
                {
                    _eventLog.WriteEntry(GetAppName() + " Use a new log file (file name had no date): {TmfFileInfo.FullName}", EventLogLevel.Error);
                }
                //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"Use a new log file (file name had no date): {TmfFileInfo.FullName}");
                DeleteOldFiles();
            }
        }

        private void DeleteOldFiles()
        {
            while (TmfFileInfo.Directory != null && TmfFileInfo.Directory.GetFiles().Count(x => x.Name.Contains(_loggerName)) >= TcTmfConstants.MAX_LOGGER_FILES_COUNT)
            {
                try
                {
                    TmfFileInfo.Directory.GetFiles().OrderBy(x => x.Name).FirstOrDefault(x => x.Name.Contains(_loggerName))?.Delete();
                }
                catch (IOException e)
                {
                    if (_eventLog != null)
                    {
                        _eventLog.WriteEntry(GetAppName() + e.Message, EventLogLevel.Error);
                    }
                    //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, e.Message);
                }
            }
        }

        public static string GetAppName()
        {
            return "TmfLogger";
        }

        #endregion methods
    }
}
