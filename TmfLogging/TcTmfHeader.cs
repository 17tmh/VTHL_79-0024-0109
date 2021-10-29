// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcTmfHeader.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace TmfLogging
{
    public class TcTmfHeader
    {
        #region constructors

        public TcTmfHeader(ReadOnlyObservableCollection<TcTmfVariableDeclaration> variableDeclarations)
        {
            // Check for file info variable
            ObservableCollection<TcTmfVariableDeclaration> allVariableDeclarations = new ObservableCollection<TcTmfVariableDeclaration>(variableDeclarations);
            TcTmfVariableDeclaration fileInfoVariable = allVariableDeclarations.FirstOrDefault(x => x.VariableName == TcTmfConstants.FILE_INFO_KEY);
            if (fileInfoVariable == null)
            {
                fileInfoVariable = new TcTmfVariableDeclaration(
                    TcTmfConstants.FILE_INFO_KEY,
                    new ReadOnlyObservableCollection<string>(
                        new ObservableCollection<string>()
                        {
                            TcTmfConstants.COMPONENT_NAME_KEY,
                            TcTmfConstants.FILE_NAME_KEY,
                            TcTmfConstants.FILE_FORMAT_VERSION_KEY,
                            TcTmfConstants.HEADER_VERSION_KEY
                        }));
                allVariableDeclarations.Add(fileInfoVariable);
            }

            FileInfoVariable = new TcTmfVariable(fileInfoVariable);

            // Check if every value[0] is "Component name"
            ObservableCollection<TcTmfVariableDeclaration> allFixedVariableDeclarations = new ObservableCollection<TcTmfVariableDeclaration>();
            foreach (TcTmfVariableDeclaration variableDeclaration in allVariableDeclarations)
            {
                if (variableDeclaration.ValueNames.Count == 0 || variableDeclaration.ValueNames[0] != TcTmfConstants.COMPONENT_NAME_KEY)
                {
                    List<string> newNames = variableDeclaration.ValueNames.ToList();
                    newNames.Insert(0, TcTmfConstants.COMPONENT_NAME_KEY);
                    allFixedVariableDeclarations.Add(new TcTmfVariableDeclaration(variableDeclaration.VariableName, new ReadOnlyObservableCollection<string>(new ObservableCollection<string>(newNames))));
                }
                else
                {
                    allFixedVariableDeclarations.Add(variableDeclaration);
                }
            }

            VariableDeclarations = new ReadOnlyObservableCollection<TcTmfVariableDeclaration>(allFixedVariableDeclarations);
            ValueCount = VariableDeclarations.Max(x => x.ValueNames.Count);
        }

        #endregion constructors

        #region properties

        public int ValueCount { get; }
        public ReadOnlyObservableCollection<TcTmfVariableDeclaration> VariableDeclarations { get; }
        public TcTmfVariable FileInfoVariable { get; }

        #endregion properties

        #region methods

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (!(obj is TcTmfHeader otherHeader))
            {
                return false;
            }

            return ValueCount == otherHeader.ValueCount
                   && VariableDeclarations.SequenceEqual(otherHeader.VariableDeclarations)
                   && Equals(FileInfoVariable, otherHeader.FileInfoVariable);
        }

        public override int GetHashCode()
        {
            return new { ValueCount, VariableDeclarations, FileInfoVariable }.GetHashCode();
        }

        public static bool GetLastTmfHeader(string filePath, out TcTmfHeader lastHeader)
        {
            ObservableCollection<TcTmfVariableDeclaration> variableDeclaration = new ObservableCollection<TcTmfVariableDeclaration>();
            bool foundDeclaration = GetIndexesOfLastVariableDeclaration(filePath, out int startIndex, out int endIndex);
            if (foundDeclaration)
            {
                string[] allLines = ReadAllLinesWriteSafe(filePath);
                for (int i = startIndex; i <= endIndex; i++)
                {
                    string[] splitLine = allLines[i].Split(';').Select(x => x.Replace("\"", string.Empty)).ToArray();
                    string[] valueNames = splitLine.Skip(3).ToArray();
                    variableDeclaration.Add(new TcTmfVariableDeclaration(splitLine[2], new ReadOnlyObservableCollection<string>(new ObservableCollection<string>(valueNames))));
                }
            }

            lastHeader = new TcTmfHeader(new ReadOnlyObservableCollection<TcTmfVariableDeclaration>(variableDeclaration));
            return foundDeclaration;
        }

        public static bool CheckIfHeaderIsLonger(string filePath, TcTmfHeader currentHeader)
        {
            if (filePath != null)
            {
                GetLastTmfHeader(filePath, out TcTmfHeader tLastTmfHeader);
                string[] allLines = ReadAllLinesWriteSafe(filePath);
                List<string> headerLines = new List<string>();
                List<int> headerLinesIndex = new List<int>();
                int index = 0;
                foreach (string logEntry in allLines)
                {
                    if (logEntry.StartsWith("\"Date\"")
                        && !headerLines.Contains(logEntry))
                    {
                        headerLines.Add(logEntry);
                        headerLinesIndex.Add(Array.IndexOf(allLines, logEntry));
                        index++;
                    }
                }
                int lastHeaderLineIndex = headerLines.Count();
                if (headerLines.Count > 2)
                {
                    string headerLineToCheck = headerLines[lastHeaderLineIndex - 2];
                    string[] headerToCheck = headerLineToCheck.Split(';').Select(x => x.Replace("\"", string.Empty)).ToArray();
                    string[] valueNamesToCheck = headerToCheck.Skip(3).ToArray();
                    if (currentHeader.VariableDeclarations[0].ValueNames.Count > valueNamesToCheck.Count())
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        public string[] ToHeaderLines(string originalFilePath, int fileVersion, string headerVersion)
        {
            FileInfoVariable.Values[TcTmfConstants.COMPONENT_NAME_KEY] = TcTmfConstants.COMPONENT_NAME_VALUE;
            FileInfoVariable.Values[TcTmfConstants.FILE_FORMAT_VERSION_KEY] = fileVersion.ToString();
            if (!string.IsNullOrEmpty(originalFilePath))
            {
                FileInfoVariable.Values[TcTmfConstants.FILE_NAME_KEY] = originalFilePath;
            }

            if (!string.IsNullOrEmpty(headerVersion))
            {
                FileInfoVariable.Values[TcTmfConstants.HEADER_VERSION_KEY] = headerVersion;
            }

            List<string> headerLines = new List<string>();
            string headerLine = "\"Date\";\"Time\";\"Data field\"";
            for (int i = 1; i <= ValueCount; i++)
            {
                headerLine += $";\"Value {i}\"";
            }

            headerLines.Add(headerLine);

            foreach (TcTmfVariableDeclaration variableDeclaration in VariableDeclarations)
            {
                headerLines.Add(variableDeclaration.ToHeaderLine(ValueCount));
            }

            headerLines.Add(FileInfoVariable.ToDataEntryLine(DateTime.Now, ValueCount));

            return headerLines.ToArray();
        }

        private static bool GetIndexesOfLastVariableDeclaration(string filePath, out int startIndex, out int endIndex)
        {
            string[] allLines = ReadAllLinesWriteSafe(filePath);
            if (allLines.Length > 0)
            {
                bool foundEndIndex = false;
                bool foundStartIndex = false;
                string endIndexVariableName = "";
                startIndex = 1;
                endIndex = allLines.Length - 1;
                for (int i = allLines.Length - 1; i >= 0; i--)
                {
                    if (!foundEndIndex && allLines[i].StartsWith("\"Date\";\"Time\";"))
                    {
                        endIndex = i;
                        endIndexVariableName = allLines[i].Split(';').Select(x => x.Replace("\"", string.Empty)).ToArray()[2];
                        foundEndIndex = true;
                    }

                    if (foundEndIndex && i > 0)
                    {
                        if (allLines[i - 1].StartsWith($"\"Date\";\"Time\";\"{endIndexVariableName}\"")
                            || !allLines[i - 1].StartsWith("\"Date\";\"Time\";"))
                        {
                            startIndex = i + 1;
                            foundStartIndex = true;
                            break;
                        }
                    }

                    if (i == 0 && foundEndIndex)
                    {
                        foundStartIndex = true;
                    }
                }

                // start index was only found if end index was found. so there is no need to check foundEndIndex
                return foundStartIndex;
            }
            else
            {
                startIndex = 0;
                endIndex = 0;
                return false;
            }
        }

        private static string[] ReadAllLinesWriteSafe(string path)
        {
            try
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (StreamReader streamReader = new StreamReader(fileStream))
                    {
                        List<string> file = new List<string>();
                        while (!streamReader.EndOfStream)
                        {
                            file.Add(streamReader.ReadLine());
                        }

                        return file.ToArray();
                    }
                }
            }
            catch (IOException)
            {
                //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"File access error for file: '{path}'.");
                return new string[0];
            }
        }

        #endregion methods
    }
}
