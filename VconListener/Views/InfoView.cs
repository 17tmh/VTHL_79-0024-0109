using VthlLibrary.Vcon;

namespace VconListener.Views
{
    public partial class InfoView : Form
    {
        public InfoView()
        {
            InitializeComponent();

            string ProductName = "VCON Test Listener";
            string HlelNumber = Common.Properties.Resources.ProductHlelNumber;
            string SupportInfo = Common.Properties.Resources.ProductSupportInfo;

            Common.Misc.GetAssemblyMetadata(typeof(MainView), out string UiName,
                                                       out string UiInformationalVersion,
                                                       out string UiAuthors,
                                                       out string UiCopyright);

            Common.Misc.GetAssemblyMetadata(typeof(IVconMessage), out string VconLibName,
                                                           out string VconLibInformationalVersion,
                                                           out string VconLibAuthors,
                                                           out string VconLibCopyright);

            Common.Misc.GetAssemblyMetadata(typeof(Common.Misc), out string CommonLibName,
                                               out string CommonLibInformationalVersion,
                                               out string CommonLibAuthors,
                                               out string CommonLibCopyright);

            label1.Text = $"Product Name: {ProductName}\r\n" +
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
                          $"{VconLibName}\r\n" +
                          $"Version: {VconLibInformationalVersion}\r\n" +
                          $"{VconLibAuthors}\r\n" +
                          $"{VconLibCopyright}\r\n" +
                          $"\r\n" +
                          $"{CommonLibName}\r\n" +
                          $"Version: {CommonLibInformationalVersion}\r\n" +
                          $"{CommonLibAuthors}\r\n" +
                          $"{CommonLibCopyright}";
        }
    }
}
