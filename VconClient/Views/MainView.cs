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

namespace VconClient.Views
{
    public partial class MainView : Form, IMainView
    {
        public event EventHandler InfoButtonClicked;
        public event EventHandler ClearReceiveBoxButtonClicked;
        public event EventHandler ClearSendBoxButtonClicked;
        public event EventHandler ConnectButtonClicked;
        public event EventHandler DisonnectButtonClicked;
        public event EventHandler<StringEventArgs> SendButtonClicked;

        public event EventHandler LoadControlButtonClicked;
        public event EventHandler LoadUnsubscribeButtonClicked;
        public event EventHandler<StringEventArgs> LoadSubscribeButtonClicked;
        public event EventHandler<StringEventArgs> LoadDirectRequestButtonClicked;

        public MainView()
        {
            InitializeComponent();
        }

        public void ReceiveDataBoxAppend(string s)
        {
            if (receiveDataBox.InvokeRequired)
            {
                receiveDataBox.Invoke(new Action<string>(ReceiveDataBoxAppend), s);
            }
            else
            {
                if (receiveDataBox.Text != String.Empty)
                {
                    receiveDataBox.AppendText($"{s}");
                }
                else
                {
                    receiveDataBox.Text = s;
                }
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
                if (receiveBox.Text != String.Empty)
                {
                    receiveBox.AppendText($"{s}");
                }
                else
                {
                    receiveBox.Text = s;
                }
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
                if (receiveDataBox.Text != String.Empty)
                {
                    receiveDataBox.AppendText($"{Environment.NewLine}{s}");
                }
                else
                {
                    receiveDataBox.Text = s;
                }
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
                if (receiveBox.Text != String.Empty)
                {
                    receiveBox.AppendText($"{Environment.NewLine}{s}");
                }
                else
                {
                    receiveBox.Text = s;
                }
            }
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
            InfoButtonClicked?.Invoke(this, e);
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
            SendButtonClicked?.Invoke(this, new StringEventArgs(sendBox.Text));
        }

        private void clearSendBoxButton_Click(object sender, EventArgs e)
        {
            ClearSendBoxButtonClicked?.Invoke(this, e);
        }

        private void clearReceiveBoxButton_Click(object sender, EventArgs e)
        {
            ClearReceiveBoxButtonClicked?.Invoke(this, e);
        }

        private void loadControlButton_Click(object sender, EventArgs e)
        {
            LoadControlButtonClicked?.Invoke(this, e);
        }

        private void loadUnsubscribeButton_Click(object sender, EventArgs e)
        {
            LoadUnsubscribeButtonClicked?.Invoke(this, e);
        }

        private void loadSubscribeButton_Click(object sender, EventArgs e)
        {
            LoadSubscribeButtonClicked?.Invoke(this, new StringEventArgs(subscribeInputTextBox.Text));
        }

        private void loadDirectRequestButton_Click(object sender, EventArgs e)
        {
            LoadDirectRequestButtonClicked?.Invoke(this, new StringEventArgs(directRequestInputTextBox.Text));
        }

        private void MainView_Load(object sender, EventArgs e)
        {

        }
    }
}
