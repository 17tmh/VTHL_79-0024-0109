using System.Net;

namespace VthlLibrary.Hs4
{
    public class Hs4Udp
    {
        public static readonly IPAddress Ip = IPAddress.Parse("172.29.108.41");
        public static readonly int Port = 0xC000;
        public static readonly IPEndPoint Endpoint = new(Ip, Port);
    }
}
