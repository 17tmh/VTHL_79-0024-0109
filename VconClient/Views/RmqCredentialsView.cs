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
    public partial class RmqCredentialsView : Form, IRmqCredentialsView
    {
        public event EventHandler<RmqParamsAvailableEventArgs> ConnectButtonClicked;

        public RmqCredentialsView()
        {
            InitializeComponent();
        }

        public void ShowUp(string hostname, string username, string password, string sessionid)
        {
            Icon = Resources.voith_logo_icon;

            hostNameTextBox.Text = hostname;
            userNameTextBox.Text = username;
            passwordTextBox.Text = password;
            sessionIdTextBox.Text = sessionid;

            ShowDialog();
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            ConnectButtonClicked?.Invoke(this, new RmqParamsAvailableEventArgs(hostNameTextBox.Text,
                                                                    userNameTextBox.Text,
                                                                    passwordTextBox.Text,
                                                                    sessionIdTextBox.Text
                                                                    ));

            Close();
        }
    }
}
