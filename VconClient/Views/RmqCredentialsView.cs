using VconClient.Properties;

namespace VconClient.Views
{
    public partial class RmqCredentialsView : Form, IRmqCredentialsView
    {
        public string Hostname { get => hostNameTextBox.Text; }
        public string Username { get => userNameTextBox.Text; }
        public string Password { get => passwordTextBox.Text; }
        public string SessionId { get => sessionIdTextBox.Text; }


        public event EventHandler ConnectButtonClicked;

        public RmqCredentialsView()
        {
            InitializeComponent();
            //Icon = Resources.voith_logo_icon;

            connectButton.Click += (_, _) =>
            {
                ConnectButtonClicked?.Invoke(this, EventArgs.Empty);
                DialogResult = DialogResult.OK;
            };
        }

        public void ShowUp(string hostname, string username, string password, string sessionid)
        {
            hostNameTextBox.Text = hostname;
            userNameTextBox.Text = username;
            passwordTextBox.Text = password;
            sessionIdTextBox.Text = sessionid;

            ShowDialog();
        }
    }
}
