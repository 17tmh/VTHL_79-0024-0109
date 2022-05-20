using VconListener.Properties;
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
            ConnectButtonClicked?.Invoke(sender, new RmqParamsAvailableEventArgs(hostNameTextBox.Text,
                                                                                 userNameTextBox.Text,
                                                                                 passwordTextBox.Text,
                                                                                 sessionIdTextBox.Text
                                                                                 ));

            Close();
        }
    }
}
