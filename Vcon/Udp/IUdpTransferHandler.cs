using System.Net;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Udp
{
    public interface IUdpTransferHandler
    {
        public IPEndPoint VconEndpoint { get; }
        int SocketExceptionCounter { get; }

        void Init();
        ObjectAccess PerformObjectAccess(ObjectAccess inputObjectAccess);
        BitAccess PerformBitAccess(BitAccess inputBitAccess);
        void Dispose();
    }
}