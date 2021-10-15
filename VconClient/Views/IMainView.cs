using System;

namespace VconClient.Views
{
    public interface IMainView
    {
        event EventHandler InfoButtonClicked;

        event EventHandler ClearReceiveBoxButtonClicked;
        event EventHandler ClearSendBoxButtonClicked;
        
        event EventHandler ConnectButtonClicked;
        event EventHandler DisonnectButtonClicked;
        
        event EventHandler<StringEventArgs> SendButtonClicked;

        event EventHandler LoadControlButtonClicked;
        event EventHandler LoadUnsubscribeButtonClicked;
        event EventHandler<StringEventArgs> LoadSubscribeButtonClicked;
        event EventHandler<StringEventArgs> LoadDirectRequestButtonClicked;

        void SendBoxSetText(string s);
        void SendBoxClear();

        void ReceiveBoxAppendLine(string s);
        void ReceiveBoxAppend(string s);
        void ReceiveBoxClear();

        void ReceiveDataBoxAppendLine(string s);
        void ReceiveDataBoxAppend(string s);
        void ReceiveDataBoxClear();

        void SetConnectDisconnectButtonsEnable(bool connectButtonEnable, bool disconnectButtonEnable);
    }
}