using Serilog;
using System.Net;
using System.Net.Sockets;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Udp
{
    public class UdpTransferHandler : IUdpTransferHandler, IDisposable
    {
        private UdpClient _udpClient;
        private EtherHlPacket _sendPacket;

        public IPEndPoint VconEndpoint { get; private set; }
        public int SocketExceptionCounter { get; private set; }

        public UdpTransferHandler()
        {
            _udpClient = new();
            _udpClient.Client.ReceiveTimeout = 500;
        }

        public void Init()
        {
            try
            {
                // From:
                // https://docs.microsoft.com/en-us/dotnet/api/system.net.sockets.udpclient.receive?view=net-6.0
                // If you specify a default remote host in the Connect method, the Receive method will accept datagrams from that host only. All other datagrams will be discarded.
                _udpClient.Connect(Hs4Udp.Endpoint);
                VconEndpoint = _udpClient.Client.LocalEndPoint as IPEndPoint;

                _sendPacket = new EtherHlPacket(EtherHlPacket.MessageType.CanFramesRequest, VconEndpoint.Address, Hs4Udp.Ip);
            }
            catch (Exception ex)
            {
                throw new Exception("UDP: Initialization failed.", ex);
            }
        }

        private ObjDirResponse SendAndReceive(ObjDirRequest objdirRequest)
        {
            _sendPacket.ClearFrameList();
            _sendPacket.AddFrame(new ObjDirCanFrame(0x08, 0x060F, objdirRequest));

            ObjDirResponse response = default;

            try
            {
                if (_sendPacket.IsConsistent() == false)
                {
                    throw new Exception("EtherHlPacket sendPacket is inconsistent.");
                }

                _sendPacket.UpdatePacketNumberAndCrc16();
                _udpClient.Send(_sendPacket.ToByteArray());

                var remoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = _udpClient.Receive(ref remoteIpEndPoint);

                EtherHlPacket receivedPacket = EtherHlPacket.TryBuildFromByteArray(data);

                if (receivedPacket is null || receivedPacket.IsPossibleRxPacketTo(_sendPacket) == false)
                {
                    throw new ParsingException("EtherHlPacket receivedPacket parsing error!");
                }

                ObjDirCanFrame canFrame = receivedPacket.FrameList[0] as ObjDirCanFrame;
                response = canFrame?.CanData as ObjDirResponse;
            }
            catch (SocketException)
            {
                SocketExceptionCounter++;
                Log.Warning($"UDP: SoketException! This happend already {SocketExceptionCounter} time(s). This may be just a timeout or there's a networking problem.");
            }
            catch (ParsingException ex)
            {
                Log.Warning($"{ex.Message} --> Must be investigated!");
            }

            return response;
        }

        public ObjectAccess PerformObjectAccess(ObjectAccess inputObjectAccess)
        {
            ObjDirRequest objDirRequest = (ObjDirRequest)inputObjectAccess.ToObjDirFrame();
            Log.Information($"UDP: {objDirRequest?.ToUserView()}");
            ObjDirResponse objDirResponse = SendAndReceive(objDirRequest);
            if (objDirResponse is not null) Log.Information($"UDP: {objDirResponse?.ToUserView(objDirRequest)}");
            ObjectAccess outputObjectAccess = objDirResponse?.ToObjectAccess();
            return outputObjectAccess;
        }

        public BitAccess PerformBitAccess(BitAccess inputBitAccess)
        {
            try
            {
                ObjDirRequest firstObjDirRequest = new ObjDirRequest(ObjDirRequest.RequestCode.Read, inputBitAccess.Address, inputBitAccess.Index, 0);
                Log.Information($"UDP: {firstObjDirRequest?.ToUserView()}");
                ObjDirResponse firstObjDirResponse = SendAndReceive(firstObjDirRequest);
                Log.Information($"UDP: {firstObjDirResponse?.ToUserView(firstObjDirRequest)}");

                ObjDirRequest secondObjDirRequest = null;
                List<byte> readResult = null;

                switch ((ObjDirResponse.ResponseCode)firstObjDirResponse.RequestResponseCode)
                {
                    case ObjDirResponse.ResponseCode.SuccessWrite:
                        throw new Exception();
                    case ObjDirResponse.ResponseCode.SuccessRead1Byte:
                        byte byteData = firstObjDirResponse.DataAsByte;
                        BitwiseOperator.PerformOperations(ref byteData, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set);
                        secondObjDirRequest = new ObjDirRequest(ObjDirRequest.RequestCode.Write1Byte, inputBitAccess.Address, inputBitAccess.Index, byteData);
                        readResult = BitwiseOperator.CheckByteForReadNumbers(byteData, inputBitAccess.Read);
                        break;
                    case ObjDirResponse.ResponseCode.SuccessRead2Byte:
                        UInt16 wordData = firstObjDirResponse.DataAsByte;
                        BitwiseOperator.PerformOperations(ref wordData, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set);
                        secondObjDirRequest = new ObjDirRequest(ObjDirRequest.RequestCode.Write2Byte, inputBitAccess.Address, inputBitAccess.Index, wordData);
                        readResult = BitwiseOperator.CheckWordForReadNumbers(wordData, inputBitAccess.Read);
                        break;
                    case ObjDirResponse.ResponseCode.SuccessRead4Byte:
                        UInt16 doubleWordData = firstObjDirResponse.DataAsByte;
                        BitwiseOperator.PerformOperations(ref doubleWordData, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set);
                        secondObjDirRequest = new ObjDirRequest(ObjDirRequest.RequestCode.Write4Byte, inputBitAccess.Address, inputBitAccess.Index, doubleWordData);
                        readResult = BitwiseOperator.CheckDoubleWordForReadNumbers(doubleWordData, inputBitAccess.Read);
                        break;
                    case ObjDirResponse.ResponseCode.Error:
                        break;
                    default:
                        break;
                }

                Log.Information($"UDP: {secondObjDirRequest?.ToUserView()}");
                ObjDirResponse secondObjDirResponse = SendAndReceive(secondObjDirRequest);
                Log.Information($"UDP: {secondObjDirResponse?.ToUserView(secondObjDirRequest)}");

                return new BitAccess("", inputBitAccess.Address, inputBitAccess.Index, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set, inputBitAccess.Read, readResult);
            }
            catch (InvalidBitnumberException)
            {
                return new BitAccess(BitAccess.ErrorBitNumberTooBig, inputBitAccess.Address, inputBitAccess.Index, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set, inputBitAccess.Read, new List<byte>());
            }
            catch (SocketException)
            {
                SocketExceptionCounter++;
                Log.Warning($"UDP: SoketException! This happend already {SocketExceptionCounter} time(s). This may be just a timeout or there's a networking problem.");
                return new BitAccess(BitAccess.ErrorHs4Communication, inputBitAccess.Address, inputBitAccess.Index, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set, inputBitAccess.Read, new List<byte>());
            }
        }

        public void Dispose()
        {
            _udpClient.Close();
            _udpClient.Dispose();
        }
    }
}
