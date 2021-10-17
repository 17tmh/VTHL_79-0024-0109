using System;
using VthlLibrary.Vcon;

namespace VconListener
{
    public interface IMainView
    {
        event EventHandler<StringInputEventArgs> AddButtonClicked;
        event EventHandler ClearButtonClicked;
        event EventHandler ConnectButtonClicked;
        event EventHandler DisonnectButtonClicked;
        event EventHandler InfoButtonClicked;

        void ReceiveTextBoxAppend(string s);
        void ReceiveTextBoxAppendLine(string s);
        void StatusTextBoxAppend(string s);
        void StatusTextBoxAppendLine(string s);
    }
}