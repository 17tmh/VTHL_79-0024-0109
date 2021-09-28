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

        void ReceiveBoxAppendLine(string s);
        void ReceiveBoxAppend(string s);
        void ReceiveBoxClear();

        void SendBoxClear();
        void SendBoxSetText(string s);


        void ReceiveDataBoxClear();
        void ReceiveDataBoxAppendLine(string s);
        void ReceiveDataBoxAppend(string s);

        void SetConnectDisconnectButtonsEnable(bool connectButtonEnable, bool disconnectButtonEnable);
    }
}