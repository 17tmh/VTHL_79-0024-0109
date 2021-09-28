using Serilog;
using System;
using System.Net;
using System.Net.Sockets;
using VthlLibrary.Hs4;

namespace Vcon.Udp
{
    public class UdpTransferHandler : IUdpTransferHandler
    {
        Socket _udpSocket;

        // IP address and port of HS4-T-A-NEO cannot be changed.
        // Use a dongle with suitable IP address (like 172.29.108.1) to reach HS4-T-A-NEO
        public IPAddress Hs4TANeoIp { get; } = IPAddress.Parse("172.29.108.41");
        public int Hs4TANeoPort { get; } = 0xC000;
        public IPAddress VconIp { get; private set; }
        public int VconPort { get; private set; }

        public UInt32 SocketExceptionCounter { get; private set; } = 0;

        public UdpTransferHandler()
        {
            _udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _udpSocket.ReceiveTimeout = 500;
        }

        public void Init()
        {
            Log.Information("UDP: Setting up communication.");

            IPEndPoint remoteEndpoint = new IPEndPoint(Hs4TANeoIp, Hs4TANeoPort);

            try
            {
                _udpSocket.Connect(remoteEndpoint);
                IPEndPoint localEndPoint = _udpSocket.LocalEndPoint as IPEndPoint;

                VconIp = localEndPoint.Address;
                VconPort = localEndPoint.Port;

                Log.Information($"UDP: Local endpoint IP address is {VconIp}.");
                Log.Information($"UDP: Local endpoint port number is {VconPort}.");
            }
            catch (Exception ex)
            {
                throw new Exception("UDP: Initialization failed.", ex);
            }
        }

        // Sync
        public ObjDirResponse SendAndReceive(ObjDirRequest objdirRequest)
        {
            EtherHlPacket sendPacket = new EtherHlPacket(EtherHlPacket.MessageType.CanFramesRequest, VconIp, Hs4TANeoIp);
            sendPacket.AddFrame(new ObjDirCanFrame(0x08, 0x060F, objdirRequest));

            ObjDirResponse response = default;

            try
            {
                if (sendPacket.IsConsistent() == false)
                {
                    throw new Exception("EtherHlPacket sendPacket is inconsistent.");
                }

                sendPacket.UpdatePacketNumberAndCrc16();
                _udpSocket.Send(sendPacket.ToByteArray());

                byte[] buffer = new byte[128];
                int size = _udpSocket.Receive(buffer);

                EtherHlPacket receivedPacket = EtherHlPacket.TryBuildFromByteArray(buffer.SubArray(0, size));

                if (receivedPacket is null || receivedPacket.IsPossibleRxPacketTo(sendPacket) == false)
                {
                    throw new ParsingException("EtherHlPacket receivedPacket parsing error!");
                }

                ObjDirCanFrame canFrame = receivedPacket.FrameList[0] as ObjDirCanFrame;
                response = canFrame?.CanData as ObjDirResponse;

                Log.Information($"UDP: {objdirRequest?.ToUserView()}");
                Log.Information($"UDP: {response?.ToUserView(objdirRequest)}");
            }
            catch (SocketException)
            {
                SocketExceptionCounter++;
                Log.Warning($"UDP: SoketException! This happend already {SocketExceptionCounter} time(s). This may be just a timeout or there's a networking problem.");
            }
            catch(ParsingException ex)
            {
                Log.Warning($"{ex.Message} --> Must be investigated!");
            }

            return response;
        }

        // Async
        //public async Task<ObjDirResponse> SendAndReceiveAsync(ObjDirRequest objdirRequest)
        //{

        //}

        public void Dispose()
        {
            _udpSocket.Close();
            _udpSocket.Dispose();
        }
    }
}
