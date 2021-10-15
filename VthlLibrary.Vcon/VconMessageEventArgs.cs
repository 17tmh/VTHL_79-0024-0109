using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon
{
    public class VconMessageEventArgs
    {
        public IVconMessage VconMessage { get; private set; }

        public VconMessageEventArgs(IVconMessage vconMessage)
        {
            VconMessage = vconMessage;
        }
    }
}
