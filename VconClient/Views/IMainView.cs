using VthlLibrary.Vcon;

namespace VconClient.Views
{
    public interface IMainView
    {
        public string SendContent { get; }
        public string InputContent { get; }

        event EventHandler InfoButtonClicked;

        event EventHandler ClearReceiveBoxButtonClicked;
        event EventHandler ClearSendBoxButtonClicked;

        event EventHandler ConnectButtonClicked;
        event EventHandler DisonnectButtonClicked;

        event EventHandler SendButtonClicked;

        event EventHandler LoadControlAndStatusRequestButtonClicked;
        event EventHandler LoadObjectRequestButtonClicked;
        event EventHandler LoadObjectSubscribeRequestButtonClicked;
        event EventHandler LoadBitRequestButtonClicked;
        event EventHandler LoadBitSubscribeRequestButtonClicked;
        event EventHandler LoadUnsubscribeRequestButtonClicked;
        event EventHandler LoadMeasurementRequestButtonClicked;

        void SendBoxSetTextThreadSafe(string s);
        void SendBoxClearThreadSafe();

        void ReceiveBoxAppendLineThreadSafe(string s);
        void ReceiveBoxAppendThreadSafe(string s);
        void ReceiveBoxClearThreadSafe();

        void ReceiveDataBoxAppendLineThreadSafe(string s);
        void ReceiveDataBoxAppendThreadSafe(string s);
        void ReceiveDataBoxClearThreadSafe();

        void SetConnectDisconnectButtonsEnable(bool connectButtonEnable, bool disconnectButtonEnable);
    }
}