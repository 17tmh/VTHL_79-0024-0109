using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VconClient
{
    public class StringEventArgs : EventArgs
    {
        public string MyString { get; private set; }

        public StringEventArgs(string myString)
        {
            MyString = myString;
        }
    }
}
