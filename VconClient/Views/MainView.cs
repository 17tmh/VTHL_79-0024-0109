using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VconClient.Properties;
using VthlLibrary.Vcon;

namespace VconClient.Views
{
    public partial class MainView : Form, IMainView
    {
        public event EventHandler InfoButtonClicked;
        public event EventHandler ClearReceiveBoxButtonClicked;
        public event EventHandler ClearSendBoxButtonClicked;
        public event EventHandler ConnectButtonClicked;
        public event EventHandler DisonnectButtonClicked;
        public event EventHandler<StringInputEventArgs> SendButtonClicked;

        public event EventHandler LoadControlAndStatusRequestButtonClicked;
        public event EventHandler<StringInputEventArgs> LoadObjectRequestButtonClicked;
        public event EventHandler<StringInputEventArgs> LoadObjectSubscribeRequestButtonClicked;
        public event EventHandler<StringInputEventArgs> LoadBitRequestButtonClicked;
        public event EventHandler<StringInputEventArgs> LoadBitSubscribeRequestButtonClicked;
        public event EventHandler LoadUnsubscribeRequestButtonClicked;
        public event EventHandler LoadMeasurementRequestButtonClicked;

        public MainView()
        {
            InitializeComponent();
        }

        public void SendBoxSetText(string s)
        {
            if (sendBox.InvokeRequired)
            {
                sendBox.Invoke(new Action<string>(SendBoxSetText), s);
            }
            else
            {
                sendBox.Text = s;
            }
        }

        public void SendBoxClear()
        {
            if (sendBox.InvokeRequired)
            {
                sendBox.Invoke(new Action(SendBoxClear));
            }
            else
            {
                sendBox.Text = String.Empty;
            }
        }

        public void ReceiveBoxAppendLine(string s)
        {
            if (receiveBox.InvokeRequired)
            {
                receiveBox.Invoke(new Action<string>(ReceiveBoxAppendLine), s);
            }
            else
            {
                receiveBox.AppendText(s + Environment.NewLine);
            }
        }

        public void ReceiveBoxAppend(string s)
        {
            if (receiveBox.InvokeRequired)
            {
                receiveBox.Invoke(new Action<string>(ReceiveBoxAppend), s);
            }
            else
            {
                receiveBox.AppendText(s);
            }
        }

        public void ReceiveBoxClear()
        {
            if (receiveBox.InvokeRequired)
            {
                receiveBox.Invoke(new Action(ReceiveBoxClear));
            }
            else
            {
                receiveBox.Text = String.Empty;
            }
        }

        public void ReceiveDataBoxAppendLine(string s)
        {
            if (receiveDataBox.InvokeRequired)
            {
                receiveDataBox.Invoke(new Action<string>(ReceiveDataBoxAppendLine), s);
            }
            else
            {
                receiveDataBox.AppendText(s + Environment.NewLine);
            }
        }

        public void ReceiveDataBoxAppend(string s)
        {
            if (receiveDataBox.InvokeRequired)
            {
                receiveDataBox.Invoke(new Action<string>(ReceiveDataBoxAppend), s);
            }
            else
            {
                receiveDataBox.AppendText(s);
            }
        }

        public void ReceiveDataBoxClear()
        {
            if (receiveDataBox.InvokeRequired)
            {
                receiveDataBox.Invoke(new Action(ReceiveDataBoxClear));
            }
            else
            {
                receiveDataBox.Text = String.Empty;
            }
        }

        private void infoButton_Click(object sender, EventArgs e)
        {
            InfoButtonClicked?.Invoke(sender, e);
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            ConnectButtonClicked?.Invoke(sender, e);
        }

        private void MainView_Shown(object sender, EventArgs e)
        {
            Icon = Resources.voith_logo_icon;
            SetConnectDisconnectButtonsEnable(true, false);
        }

        public void SetConnectDisconnectButtonsEnable(bool connectButtonEnable, bool disconnectButtonEnable)
        {
            if (connectButton.InvokeRequired)
            {
                connectButton.Invoke(new Action<bool,bool>(SetConnectDisconnectButtonsEnable), connectButtonEnable, disconnectButtonEnable);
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
            DisonnectButtonClicked?.Invoke(sender, e);
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            SendButtonClicked?.Invoke(sender, new StringInputEventArgs(sendBox.Text));
        }

        private void clearSendBoxButton_Click(object sender, EventArgs e)
        {
            ClearSendBoxButtonClicked?.Invoke(sender, e);
        }

        private void clearReceiveBoxButton_Click(object sender, EventArgs e)
        {
            ClearReceiveBoxButtonClicked?.Invoke(sender, e);
        }

        private void loadControlAndStatusRequestButton_Click(object sender, EventArgs e)
        {
            LoadControlAndStatusRequestButtonClicked?.Invoke(sender, e);
        }

        private void loadUnsubscribeButton_Click(object sender, EventArgs e)
        {
            LoadUnsubscribeRequestButtonClicked?.Invoke(sender, e);
        }

        private void loadSubscribeButton_Click(object sender, EventArgs e)
        {
            LoadObjectSubscribeRequestButtonClicked?.Invoke(sender, new StringInputEventArgs(inputTextBox.Text));
        }

        private void loadDirectRequestButton_Click(object sender, EventArgs e)
        {
            LoadObjectRequestButtonClicked?.Invoke(sender, new StringInputEventArgs(inputTextBox.Text));
        }

        private void loadBitRequestButton_Click(object sender, EventArgs e)
        {
            LoadBitRequestButtonClicked?.Invoke(sender, new StringInputEventArgs(inputTextBox.Text));
        }

        private void loadBitSubscribeRequestButton_Click(object sender, EventArgs e)
        {
            LoadBitSubscribeRequestButtonClicked?.Invoke(sender, new StringInputEventArgs(inputTextBox.Text));
        }

        private void loadMeasurementRequestButton_Click(object sender, EventArgs e)
        {
            LoadMeasurementRequestButtonClicked?.Invoke(sender, e);
        }
    }
}
