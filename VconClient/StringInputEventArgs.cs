using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VconClient
{
    public class StringInputEventArgs : EventArgs
    {
        public string StringInput { get; private set; }

        public StringInputEventArgs(string stringInput)
        {
            StringInput = stringInput;
        }
    }
}
