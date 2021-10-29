// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcTmfVariable.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Linq;

namespace TmfLogging
{
    public class TcTmfVariable : TcTmfVariableDeclaration
    {
        #region constructors

        public TcTmfVariable(TcTmfVariableDeclaration declaration) : base(declaration.VariableName, declaration.ValueNames)
        {
            Values = new TcTmfVariableValues(ValueNames.ToArray());
        }

        #endregion constructors

        #region properties

        public TcTmfVariableValues Values { get; }

        #endregion properties

        #region methods

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (!(obj is TcTmfVariable otherVariable))
            {
                return false;
            }

            return Equals(otherVariable) && Equals(Values, otherVariable.Values);
        }

        public override int GetHashCode()
        {
            return Values.GetHashCode();
        }

        public string ToDataEntryLine(DateTime timestamp, int maxValueCount)
        {
            if (ValueNames.Contains(TcTmfConstants.COMPONENT_NAME_KEY))
            {
                Values[TcTmfConstants.COMPONENT_NAME_KEY] = TcTmfConstants.COMPONENT_NAME_VALUE;
            }

            string variableLine = $"\"{timestamp.ToUniversalTime().Date:yyyy-MM-dd}\";\"{timestamp.ToUniversalTime().TimeOfDay:hh\\:mm\\:ss\\,fff}\";\"{VariableName}\";";
            variableLine += string.Join(";", Values.ValueValues.Select(x => $"\"{x}\""));

            // Fill up with empty values
            if (maxValueCount > Values.Count)
            {
                for (int i = 0; i < maxValueCount - Values.Count; i++)
                {
                    variableLine += ";\"\"";
                }
            }

            return variableLine;
        }

        #endregion methods
    }
}
