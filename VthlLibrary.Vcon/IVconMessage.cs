using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon
{
    public interface IVconMessage
    {
        VconHeader Header { get; set; }
    }
}
