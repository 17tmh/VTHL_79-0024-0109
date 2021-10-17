using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VthlLibrary.Vcon;

namespace VconListener
{
    public partial class MainView : Form, IMainView
    {
        public event EventHandler InfoButtonClicked;
        public event EventHandler ClearButtonClicked;
        public event EventHandler ConnectButtonClicked;
        public event EventHandler DisonnectButtonClicked;
        public event EventHandler<StringInputEventArgs> AddButtonClicked;

        public MainView()
        {
            InitializeComponent();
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
            ClearButtonClicked?.Invoke(sender, e);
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
    }
}
