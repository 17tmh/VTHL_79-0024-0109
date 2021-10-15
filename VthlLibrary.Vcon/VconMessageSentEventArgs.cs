using System;

namespace VthlLibrary.Vcon
{
    public class VconMessageSentEventArgs : EventArgs
    {
        public ParsingResult ParsingResult { get; private set; }
        public IVconMessage VconMessage { get; private set; }

        public VconMessageSentEventArgs(ParsingResult parsingResult, IVconMessage vconMessage)
        {
            ParsingResult = parsingResult;
            VconMessage = vconMessage;
        }
    }
}
