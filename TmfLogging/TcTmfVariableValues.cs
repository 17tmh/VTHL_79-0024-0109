// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcTmfVariableValues.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;

namespace TmfLogging
{
    public class TcTmfVariableValues
    {
        #region fields

        private readonly Dictionary<string, string> _values;

        #endregion fields

        #region constructors

        public TcTmfVariableValues(string[] valueNames)
        {
            if (valueNames == null)
            {
                throw new ArgumentNullException(nameof(valueNames));
            }

            if (valueNames.Length < 1)
            {
                throw new ArgumentException("Define at least 1 value");
            }

            _values = new Dictionary<string, string>();
            foreach (string valueName in valueNames)
            {
                if (!String.IsNullOrEmpty(valueName))
                {
                    _values.Add(valueName, string.Empty);
                }
            }
        }

        #endregion constructors

        #region properties

        public string this[string key]
        {
            get => _values[key];
            set
            {
                string newValue = value;
                if (newValue.Length > TcTmfConstants.MAX_VALUE_LENGTH)
                {
                    newValue = newValue.Substring(0, TcTmfConstants.MAX_VALUE_LENGTH);
                    //TcLog.Error(TcGeneralConstant.LOG_CATEGORY, $"Value values must not be longer than {TcTmfConstants.MAX_VALUE_LENGTH}chars. Value name: {key} and value: {value} is trimmed to {newValue}");
                }

                _values[key] = newValue;
            }
        }

        public string[] ValueNames
        {
            get
            {
                return _values.Select(x => x.Key).ToArray();
            }
        }

        public string[] ValueValues
        {
            get
            {
                return _values.Select(x => x.Value).ToArray();
            }
        }

        public int Count => _values.Count;

        #endregion properties

        #region methods

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (!(obj is TcTmfVariableValues otherVariableValues))
            {
                return false;
            }

            return ValueNames.SequenceEqual(otherVariableValues.ValueNames) && ValueValues.SequenceEqual(otherVariableValues.ValueValues);
        }

        public override int GetHashCode()
        {
            return new { Count, ValueNames, ValueValues }.GetHashCode();
        }

        #endregion methods
    }
}
