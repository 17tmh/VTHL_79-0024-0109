using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VconClient.Properties;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;

namespace VconClient.Views
{
    public partial class InfoView : Form, IInfoView
    {
        public InfoView()
        {
            InitializeComponent();
        }

        public void ShowUp()
        {
            info1Label.Text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;
            info2Label.Text = $"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion}";
            info3Label.Text = $"HL_EL: {Resources.HlelNumber}";
            info6Label.Text = $"{Resources.Authors}";
            info7Label.Text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>().Company;
            info8Label.Text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>().Copyright;

            ShowDialog();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InfoView_Shown(object sender, EventArgs e)
        {
            Icon = Resources.voith_logo_icon;
        }
    }
}
