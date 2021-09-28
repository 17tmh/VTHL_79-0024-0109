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
    public partial class RmqCredentialsView : Form, IRmqCredentialsView
    {
        public event EventHandler<ConnectEventArgs> ConnectButtonClicked;

        public RmqCredentialsView()
        {
            InitializeComponent();
        }

        public void ShowUp(string hostname, string username, string password, string virtualhost, string exchangename, string sessionid)
        {
            Icon = Resources.voith_logo_icon;

            hostNameTextBox.Text = hostname;
            userNameTextBox.Text = username;
            passwordTextBox.Text = password;
            virtualHostTextBox.Text = virtualhost;
            exchangeNameTextBox.Text = exchangename;
            sessionIdTextBox.Text = sessionid;

            ShowDialog();
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            ConnectButtonClicked?.Invoke(this, new ConnectEventArgs(hostNameTextBox.Text,
                                                                    userNameTextBox.Text,
                                                                    passwordTextBox.Text,
                                                                    virtualHostTextBox.Text,
                                                                    exchangeNameTextBox.Text,
                                                                    sessionIdTextBox.Text
                                                                    ));

            Close();
        }
    }
}
