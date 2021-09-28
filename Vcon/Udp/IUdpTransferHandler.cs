using System.Threading.Tasks;
using VthlLibrary;
using System;
using VthlLibrary.Hs4;

namespace Vcon.Udp
{
    public interface IUdpTransferHandler : IDisposable
    {
        //Task<ObjDirResponse> SendAndReceiveAsync(ObjDirRequest objdirRequest);
        ObjDirResponse SendAndReceive(ObjDirRequest objdirRequest);
        void Init();
    }
}