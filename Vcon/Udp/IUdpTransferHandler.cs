using System.Net;
using VthlLibrary.Hs4;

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
        ObjDirResponse SendAndReceive(ObjDirRequest objdirRequest);
        void Dispose();
    }
}