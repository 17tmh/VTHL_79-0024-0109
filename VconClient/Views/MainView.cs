using VconClient.Properties;
using VconClient.UiUtils;
using VthlLibrary.Vcon;

namespace VconClient.Views
{
    public partial class MainView : Form, IMainView
    {
        public string SendContent { get => sendBox.Text; }

        public string InputContent { get => inputTextBox.Text; }

        public event EventHandler InfoButtonClicked;
        public event EventHandler ClearReceiveBoxButtonClicked;
        public event EventHandler ClearSendBoxButtonClicked;
        public event EventHandler ConnectButtonClicked;
        public event EventHandler DisonnectButtonClicked;


        public event EventHandler SendButtonClicked;

        public event EventHandler LoadControlAndStatusRequestButtonClicked;
        public event EventHandler LoadObjectRequestButtonClicked;
        public event EventHandler LoadObjectSubscribeRequestButtonClicked;
        public event EventHandler LoadBitRequestButtonClicked;
        public event EventHandler LoadBitSubscribeRequestButtonClicked;
        public event EventHandler LoadUnsubscribeRequestButtonClicked;
        public event EventHandler LoadMeasurementRequestButtonClicked;



        public MainView()
        {
            InitializeComponent();
            Icon = Resources.voith_logo_icon;

            Shown += (_, _) => SetConnectDisconnectButtonsEnable(true, false);

            connectButton.Click += (_, _) => ConnectButtonClicked?.Invoke(this, EventArgs.Empty);
            disconnectButton.Click += (_, _) => DisonnectButtonClicked?.Invoke(this, EventArgs.Empty);
            infoButton.Click += (_, _) => InfoButtonClicked?.Invoke(this, EventArgs.Empty);

            clearSendBoxButton.Click += (_, _) => ClearSendBoxButtonClicked?.Invoke(this, EventArgs.Empty);
            clearReceiveBoxButton.Click += (_, _) => ClearReceiveBoxButtonClicked?.Invoke(this, EventArgs.Empty);
            sendButton.Click += (_, _) => SendButtonClicked?.Invoke(this, EventArgs.Empty);

            loadControlAndStatusRequestButton.Click += (_, _) => LoadControlAndStatusRequestButtonClicked?.Invoke(this, EventArgs.Empty);
            loadObjectRequestButton.Click += (_, _) => LoadObjectRequestButtonClicked?.Invoke(this, EventArgs.Empty);
            loadObjectSubscribeButton.Click += (_, _) => LoadObjectSubscribeRequestButtonClicked?.Invoke(this, EventArgs.Empty);
            loadBitRequestButton.Click += (_, _) => LoadBitRequestButtonClicked?.Invoke(this, EventArgs.Empty);
            loadBitSubscribeRequestButton.Click += (_, _) => LoadBitSubscribeRequestButtonClicked?.Invoke(this, EventArgs.Empty);
            loadUnsubscribeRequestButton.Click += (_, _) => LoadUnsubscribeRequestButtonClicked?.Invoke(this, EventArgs.Empty);
            loadMeasurementRequestButton.Click += (_, _) => LoadMeasurementRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        public void SendBoxSetTextThreadSafe(string s) => sendBox.SetTextThreadSafe(s, false);
        public void SendBoxClearThreadSafe() => sendBox.ClearThreadSafe(false);
        public void ReceiveBoxAppendLineThreadSafe(string s) => receiveBox.AppendLineThreadSafe(s, false);
        public void ReceiveBoxAppendThreadSafe(string s) => receiveBox.AppendThreadSafe(s, false);
        public void ReceiveBoxClearThreadSafe() => receiveBox.ClearThreadSafe(false);
        public void ReceiveDataBoxAppendLineThreadSafe(string s) => receiveDataBox.AppendLineThreadSafe(s, false);
        public void ReceiveDataBoxAppendThreadSafe(string s) => receiveDataBox.AppendThreadSafe(s, false);
        public void ReceiveDataBoxClearThreadSafe() => receiveDataBox.ClearThreadSafe(false);


        public void SetConnectDisconnectButtonsEnable(bool connectButtonEnable, bool disconnectButtonEnable)
        {
            if (connectButton.InvokeRequired)
            {
                connectButton.Invoke(new Action<bool, bool>(SetConnectDisconnectButtonsEnable), connectButtonEnable, disconnectButtonEnable);
            }
            else
            {
                connectButton.Enabled = connectButtonEnable;
                disconnectButton.Enabled = disconnectButtonEnable;
                sendButton.Enabled = disconnectButton.Enabled;
            }
        }
    }
}
