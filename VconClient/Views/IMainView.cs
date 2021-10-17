using System;
using VthlLibrary.Vcon;

namespace VconClient.Views
{
    public interface IMainView
    {
        event EventHandler InfoButtonClicked;

        event EventHandler ClearReceiveBoxButtonClicked;
        event EventHandler ClearSendBoxButtonClicked;
        
        event EventHandler ConnectButtonClicked;
        event EventHandler DisonnectButtonClicked;
        
        event EventHandler<StringInputEventArgs> SendButtonClicked;

        event EventHandler LoadControlAndStatusRequestButtonClicked;
        event EventHandler<StringInputEventArgs> LoadObjectRequestButtonClicked;
        event EventHandler<StringInputEventArgs> LoadObjectSubscribeRequestButtonClicked;
        event EventHandler<StringInputEventArgs> LoadBitRequestButtonClicked;
        event EventHandler<StringInputEventArgs> LoadBitSubscribeRequestButtonClicked;
        event EventHandler LoadUnsubscribeRequestButtonClicked;
        event EventHandler LoadMeasurementRequestButtonClicked;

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