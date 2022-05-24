using ProfiConfig.Utils;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;

namespace VconClient.Views
{
    public partial class InfoView : Form, IInfoView
    {
        public InfoView()
        {
            InitializeComponent();

            closeButton.Click += (_, _) => DialogResult = DialogResult.OK;
            _copyButton.Click += (_, _) => Clipboard.SetText(_infoTextBox.Text);
        }

        public void ShowUp()
        {
            //string ProductName = Common.Properties.Resources.ProductName;
            //string HlelNumber = Common.Properties.Resources.ProductHlelNumber;
            //string SupportInfo = Common.Properties.Resources.ProductSupportInfo;

            string ProductName = "???";
            string HlelNumber = "???";
            string SupportInfo = "???";

            Misc.GetAssemblyMetadata(typeof(MainView), out string UiName,
                                                       out string UiInformationalVersion,
                                                       out string UiAuthors,
                                                       out string UiCopyright);

            Misc.GetAssemblyMetadata(typeof(ObjDirFrame), out string Hs4LibName,
                                                          out string Hs4LibInformationalVersion,
                                                          out string Hs4LibAuthors,
                                                          out string Hs4LibCopyright);

            Misc.GetAssemblyMetadata(typeof(IVconMessage), out string VconLibName,
                                                           out string VconLibInformationalVersion,
                                                           out string VconLibAuthors,
                                                           out string VconLibCopyright);

            _infoTextBox.Text = $"Product Name: {ProductName}\r\n" +
                                $"Product HL-EL-Number: {HlelNumber}\r\n" +
                                $"Contact {SupportInfo} for support.\r\n" +
                                $"\r\n" +
                                $"Application:\r\n" +
                                $"===============\r\n" +
                                $"{UiName}\r\n" +
                                $"Version: {UiInformationalVersion}\r\n" +
                                $"{UiAuthors}\r\n" +
                                $"{UiCopyright}\r\n" +
                                $"\r\n" +
                                $"Class libraries:\r\n" +
                                $"===============\r\n" +
                                $"{Hs4LibName}\r\n" +
                                $"Version: {Hs4LibInformationalVersion}\r\n" +
                                $"{Hs4LibAuthors}\r\n" +
                                $"{Hs4LibCopyright}\r\n" +
                                $"\r\n" +
                                $"{VconLibName}\r\n" +
                                $"Version: {VconLibInformationalVersion}\r\n" +
                                $"{VconLibAuthors}\r\n" +
                                $"{VconLibCopyright}";

            ShowDialog();
        }
    }
}
