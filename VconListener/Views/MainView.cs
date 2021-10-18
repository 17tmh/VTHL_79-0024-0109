using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VconListener.Properties;
using VthlLibrary.Vcon;

namespace VconListener
{
    public partial class MainView : Form, IMainView
    {
        public event EventHandler InfoButtonClicked;
        public event EventHandler ConnectButtonClicked;
        public event EventHandler DisonnectButtonClicked;
        public event EventHandler<StringInputEventArgs> AddButtonClicked;

        public MainView()
        {
            InitializeComponent();
        }

        private void MainView_Shown(object sender, EventArgs e)
        {
            Icon = Resources.voith_logo_icon;
            SetButtonsEnable(true, false, false);
        }

        private void ConnectButton_Click(object sender, EventArgs e)
        {
            ConnectButtonClicked?.Invoke(sender, e);
        }

        private void DisconnectButton_Click(object sender, EventArgs e)
        {
            DisonnectButtonClicked?.Invoke(sender, e);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            AddButtonClicked?.Invoke(sender, new StringInputEventArgs(addTextBox.Text));
        }

        private void InfoButton_Click(object sender, EventArgs e)
        {
            InfoButtonClicked?.Invoke(sender, e);
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ReceiveTextBox.Text = string.Empty;
        }

        public void StatusTextBoxAppendLine(string s)
        {
            if (StatusTextBox.InvokeRequired)
            {
                StatusTextBox.Invoke(new Action<string>(StatusTextBoxAppendLine), s);
            }
            else
            {
                StatusTextBox.AppendText(s + Environment.NewLine);
            }
        }

        public void StatusTextBoxAppend(string s)
        {
            if (StatusTextBox.InvokeRequired)
            {
                StatusTextBox.Invoke(new Action<string>(StatusTextBoxAppend), s);
            }
            else
            {
                StatusTextBox.AppendText(s);
            }
        }

        public void ReceiveTextBoxAppendLine(string s)
        {
            if (ReceiveTextBox.InvokeRequired)
            {
                ReceiveTextBox.Invoke(new Action<string>(ReceiveTextBoxAppendLine), s);
            }
            else
            {
                ReceiveTextBox.AppendText(s + Environment.NewLine);
            }
        }

        public void ReceiveTextBoxAppend(string s)
        {
            if (ReceiveTextBox.InvokeRequired)
            {
                ReceiveTextBox.Invoke(new Action<string>(ReceiveTextBoxAppend), s);
            }
            else
            {
                ReceiveTextBox.AppendText(s);
            }
        }

        public void SetButtonsEnable(bool connectButtonEnable, bool disconnectButtonEnable, bool addButtonEnable)
        {
            if (ConnectButton.InvokeRequired)
            {
                ConnectButton.Invoke(new Action<bool, bool, bool>(SetButtonsEnable), connectButtonEnable, disconnectButtonEnable, addButtonEnable);
            }
            else
            {
                ConnectButton.Enabled = connectButtonEnable;
                DisconnectButton.Enabled = disconnectButtonEnable;
                AddButton.Enabled = addButtonEnable;
            }
        }


    }
}
