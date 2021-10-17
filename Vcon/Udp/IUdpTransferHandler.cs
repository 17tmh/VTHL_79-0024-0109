using System.Net;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Udp
{
    public interface IUdpTransferHandler
    {
        IPAddress Hs4TANeoIp { get; }
        int Hs4TANeoPort { get; }
        IPAddress VconIp { get; }
        int VconPort { get; }

        uint SocketExceptionCounter { get; }

        void Init();
        ObjectAccess PerformObjectAccess(ObjectAccess inputObjectAccess);
        BitAccess PerformBitAccess(BitAccess inputBitAccess);
        void Dispose();
    }
}