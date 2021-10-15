using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon
{
    public interface IVconMessage
    {
        Header Header { get; }
        string GetRountingKeyForSending();
    }
}
