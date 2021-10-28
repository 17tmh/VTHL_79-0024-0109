using System;
using System.Collections.Generic;
using System.Text;

namespace VthlLibrary.Hs4
{
    public static class Visualization
    {
        private static uint _reqResStringFieldWidth = 20;
        public const string ExceptionString = "Unexpected error occurred. Please contact Voith.";

        public static void SetReqResStringFieldWidth(uint reqResStringFieldWidth)
        {
            _reqResStringFieldWidth = reqResStringFieldWidth;
        }

        public static uint GetReqResStringFieldWidth()
        {
            return _reqResStringFieldWidth;
        }
    }
}
