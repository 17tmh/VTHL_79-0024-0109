using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VconClient
{
    public class MessageSentEventArgs : EventArgs
    {
        public string MyString { get; private set; }
        public Type MyType { get; private set; }

        public MessageSentEventArgs(string myString, Type myType)
        {
            MyString = myString;
            MyType = myType;
        }
    }
}
