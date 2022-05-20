// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcTmfVariableDeclaration.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace TmfLogging
{
    public class TcTmfVariableDeclaration : IEquatable<TcTmfVariableDeclaration>
    {
        #region constructors

        public TcTmfVariableDeclaration(string variableName, ReadOnlyObservableCollection<string> valueNames)
        {
            if (string.IsNullOrEmpty(variableName))
            {
                throw new ArgumentNullException(nameof(variableName));
            }

            ValueNames = valueNames ?? throw new NullReferenceException(nameof(valueNames));

            if (ValueNames.Any(x => x.Length + variableName.Length > TcTmfConstants.MAX_VALUE_NAME_PATH_LENGTH))
            {
                //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"All value names plus variable name must not be longer than 117chars (These names are too long: {string.Join(", ", ValueNames.Where(x => x.Length + variableName.Length > TcTmfConstants.MAX_VALUE_NAME_PATH_LENGTH))}).");
            }

            VariableName = variableName;
        }

        #endregion constructors

        #region properties

        public string VariableName { get; }
        public ReadOnlyObservableCollection<string> ValueNames { get; }

        #endregion properties

        #region methods

        public bool Equals(TcTmfVariableDeclaration other)
        {
            if (other == null)
            {
                return false;
            }

            bool isEqual = VariableName == other.VariableName;
            if (isEqual)
            {
                if (ValueNames.Count == other.ValueNames.Count)
                {
                    isEqual = ValueNames.SequenceEqual(other.ValueNames);
                }
                else if (ValueNames.Count < other.ValueNames.Count)
                {
                    for (int i = 0; i < ValueNames.Count; i++)
                    {
                        isEqual = ValueNames[i] == other.ValueNames[i];
                        if (!isEqual)
                        {
                            break;
                        }
                    }

                    if (isEqual)
                    {
                        for (int i = ValueNames.Count; i < other.ValueNames.Count; i++)
                        {
                            isEqual = other.ValueNames[i] == string.Empty;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < other.ValueNames.Count; i++)
                    {
                        isEqual = ValueNames[i] == other.ValueNames[i];
                        if (!isEqual)
                        {
                            break;
                        }
                    }

                    if (isEqual)
                    {
                        for (int i = other.ValueNames.Count; i < ValueNames.Count; i++)
                        {
                            isEqual = ValueNames[i] == string.Empty;
                        }
                    }
                }
            }

            return isEqual;
        }

        public override bool Equals(object obj) => Equals(obj as TcTmfVariableDeclaration);

        public override int GetHashCode()
        {
            return new { VariableName, ValueNames }.GetHashCode();
        }

        public string ToHeaderLine(int maxValueCount)
        {
            string variableLine = $"\"Date\";\"Time\";\"{VariableName}\";";
            variableLine += string.Join(";", ValueNames.Select(x => $"\"{x}\""));

            // Fill up with empty names
            int diffCount = maxValueCount - ValueNames.Count;
            if (diffCount > 0)
            {
                for (int i = 0; i < diffCount; i++)
                {
                    variableLine += ";\"\"";
                }
            }

            return variableLine;
        }

        #endregion methods
    }
}
