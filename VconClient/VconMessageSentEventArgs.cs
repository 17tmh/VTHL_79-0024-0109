using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon;

namespace VconClient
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
