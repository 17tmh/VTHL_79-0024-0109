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
        }

        public void SendBoxSetTextThreadSafe(string s) => sendBox.SetTextThreadSafe(s, false);
        public void SendBoxClearThreadSafe() => sendBox.ClearThreadSafe(false);
        public void ReceiveBoxAppendLineThreadSafe(string s) => receiveBox.AppendLineThreadSafe(s, false);
        public void ReceiveBoxAppendThreadSafe(string s) => receiveBox.AppendThreadSafe(s, false);
        public void ReceiveBoxClearThreadSafe() => receiveBox.ClearThreadSafe(false);
        public void ReceiveDataBoxAppendLineThreadSafe(string s) => receiveDataBox.AppendLineThreadSafe(s, false);
        public void ReceiveDataBoxAppendThreadSafe(string s) => receiveDataBox.AppendThreadSafe(s, false);
        public void ReceiveDataBoxClearThreadSafe() => receiveDataBox.ClearThreadSafe(false);



        private void infoButton_Click(object sender, EventArgs e)
        {
            InfoButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            ConnectButtonClicked?.Invoke(this, EventArgs.Empty);
        }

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

        private void disconnectButton_Click(object sender, EventArgs e)
        {
            DisonnectButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            SendButtonClicked?.Invoke(sender, new StringInputEventArgs(sendBox.Text));
        }

        private void clearSendBoxButton_Click(object sender, EventArgs e)
        {
            ClearSendBoxButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void clearReceiveBoxButton_Click(object sender, EventArgs e)
        {
            ClearReceiveBoxButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadControlAndStatusRequestButton_Click(object sender, EventArgs e)
        {
            LoadControlAndStatusRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadUnsubscribeButton_Click(object sender, EventArgs e)
        {
            LoadUnsubscribeRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadSubscribeButton_Click(object sender, EventArgs e)
        {
            LoadObjectSubscribeRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadDirectRequestButton_Click(object sender, EventArgs e)
        {
            LoadObjectRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadBitRequestButton_Click(object sender, EventArgs e)
        {
            LoadBitRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadBitSubscribeRequestButton_Click(object sender, EventArgs e)
        {
            LoadBitSubscribeRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void loadMeasurementRequestButton_Click(object sender, EventArgs e)
        {
            LoadMeasurementRequestButtonClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
