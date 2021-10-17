using Serilog;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Udp
{
    public class UdpTransferHandler : IUdpTransferHandler, IDisposable
    {
        private Socket _udpSocket;
        private EtherHlPacket _sendPacket;
        private byte[] _receiveBuffer = new byte[128];

        // IP address and port of HS4-T-A-NEO cannot be changed.
        // Use a dongle with suitable IP address (like 172.29.108.1) to reach HS4-T-A-NEO
        public IPAddress Hs4TANeoIp { get; } = IPAddress.Parse("172.29.108.41");
        public int Hs4TANeoPort { get; } = 0xC000;
        public IPAddress VconIp { get; private set; }
        public int VconPort { get; private set; }

        public UInt32 SocketExceptionCounter { get; private set; }



        public UdpTransferHandler()
        {
            _udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _udpSocket.ReceiveTimeout = 500;
        }

        public void Init()
        {
            try
            {
                IPEndPoint remoteEndpoint = new IPEndPoint(Hs4TANeoIp, Hs4TANeoPort);
                _udpSocket.Connect(remoteEndpoint);
                IPEndPoint localEndPoint = _udpSocket.LocalEndPoint as IPEndPoint;

                VconIp = localEndPoint.Address;
                VconPort = localEndPoint.Port;

                _sendPacket = new EtherHlPacket(EtherHlPacket.MessageType.CanFramesRequest, VconIp, Hs4TANeoIp);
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
                _udpSocket.Send(_sendPacket.ToByteArray());

                Int32 size = _udpSocket.Receive(_receiveBuffer);
                EtherHlPacket receivedPacket = EtherHlPacket.TryBuildFromByteArray(_receiveBuffer.SubArray(0, size));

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
            Log.Information($"UDP: {objDirResponse?.ToUserView(objDirRequest)}");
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

                if (firstObjDirResponse is null) return null;

                ObjDirRequest secondObjDirRequest = null;
                List<byte> readResult = null;

                switch ((ObjDirResponse.ResponseCode)firstObjDirResponse.RequestResponseCode)
                {
                    case ObjDirResponse.ResponseCode.SuccessWrite:
                        throw new Exception();
                        break;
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
                ObjDirResponse secondObjDirResponse = SendAndReceive(firstObjDirRequest);
                Log.Information($"UDP: {secondObjDirResponse?.ToUserView(secondObjDirRequest)}");

                return new BitAccess("", inputBitAccess.Address, inputBitAccess.Index, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set, readResult);
            }
            catch (InvalidBitnumberException)
            {
                return new BitAccess(BitAccess.ErrorBitNumberTooBig, inputBitAccess.Address, inputBitAccess.Index, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set, new List<byte>());
            }
            catch (SocketException)
            {
                SocketExceptionCounter++;
                Log.Warning($"UDP: SoketException! This happend already {SocketExceptionCounter} time(s). This may be just a timeout or there's a networking problem.");
                return new BitAccess(BitAccess.ErrorHs4Communication, inputBitAccess.Address, inputBitAccess.Index, inputBitAccess.Toggle, inputBitAccess.Clear, inputBitAccess.Set, new List<byte>());
            }

        }

        public void Dispose()
        {
            _udpSocket.Close();
            _udpSocket.Dispose();
        }
    }
}
