using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Linq;
using System.Reflection;

namespace VthlLibrary.Hs4
{
    public class EtherHlPacket : IByteArraySerializableWithVariableLength
    {
        public enum MessageType : UInt16
        {
            EchoRequest = 0x0010,
            EchoResponse = 0x0011,
            CanFramesRequest = 0x0012,
            CanFramesResponse = 0x0013,
            Block256BytesResponse = 0x0014,
            NtpRequest = 0x0020,
            UnknownByServerResponse = 0x8000,
        }

        public const int MinLength = 20;

        public static readonly byte[] Prefix = Encoding.ASCII.GetBytes("HLCAN");        // Packet Bytes: [0:4]
        public MessageType MsgType { get; private set; }                                // Packet Bytes: [5:6]
        public IPAddress SrcIp { get; private set; }                                    // Packet Bytes: [7:10]
        public IPAddress DstIp { get; private set; }                                    // Packet Bytes: [11:14]
        public byte FrameCounter { get; private set; }                                  // Packet Bytes: [15]
        public UInt16 PacketNumber { get; private set; }                                // Packet Bytes: [16:17]
        public List<IByteArraySerializableWithFixedLength> FrameList { get; private set; }      // Packet Bytes: [18:?]
        public UInt16 Crc16 { get; private set; }                                       // Packet Bytes: [VariableLength-2:VariableLength-1]

        public int VariableLength { get { return ToByteArray().Length; } }

        public EtherHlPacket(MessageType msgType, IPAddress srcIp, IPAddress dstIp) :
            this(msgType, srcIp, dstIp, 0x00, 0x0000, 0x0000){ }

        private EtherHlPacket(MessageType msgType, IPAddress srcIp, IPAddress dstIp, byte frameCounter, ushort packetNumber, ushort crc16)
        {
            MsgType = msgType;
            SrcIp = srcIp;
            DstIp = dstIp;
            FrameCounter = frameCounter;
            PacketNumber = packetNumber;
            FrameList = new List<IByteArraySerializableWithFixedLength>();
            Crc16 = crc16;
        }

        public void Reset()
        {
            FrameCounter = 0x00;
            FrameList.Clear();
            Crc16 = 0x0000;
        }


        public byte[] ToByteArray()
        {
            byte[][] arrays = new byte[6 + FrameList.Count + 1][];

            var index = 0;

            arrays[index++] = Prefix;
            arrays[index++] = BitConverter.GetBytes((UInt16)MsgType);
            arrays[index++] = SrcIp.GetAddressBytes();
            arrays[index++] = DstIp.GetAddressBytes();
            arrays[index++] = new byte[] { FrameCounter };
            arrays[index++] = BitConverter.GetBytes(PacketNumber);

            foreach (IByteArraySerializableWithFixedLength frame in FrameList)
            {
                arrays[index++] = frame.ToByteArray();
            }

            arrays[index++] = BitConverter.GetBytes(Crc16);

            byte[] returnArray = Utilities.Combine(arrays);
            return returnArray;
        }

        public bool IsConsistent()
        {
            if (FrameList.HasElementsOfSingleType() == false)
            {
                return false;
            }

            if (FrameList.Count != FrameCounter)
            {
                return false;
            }

            if (FrameList.IsEmpty() == true)
            {
                if (FrameCounter != 0x00)
                {
                    return false;
                }
            }
            else
            {
                if (FrameList[0].FixedLength != MsgTypeToFrameLength(MsgType))
                {
                    return false;
                }
            }

            return true;
        }

        public void UpdatePacketNumberAndCrc16()
        {
            PacketNumber++;
            Crc16 = HL_CRC.CRC16Calculation(ToByteArray(), ToByteArray().Length - sizeof(UInt16));
        }

        public bool HasCorrectCrc16()
        {
            if (Crc16 == HL_CRC.CRC16Calculation(ToByteArray(), ToByteArray().Length - sizeof(UInt16)))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void AddFrame(IByteArraySerializableWithFixedLength frame)
        {
            FrameList.Add(frame);
            FrameCounter++;
        }

        public static EtherHlPacket TryBuildFromByteArray(byte[] input)
        {
            if (input.Length < MinLength)
            {
                return null;
            }

            MessageType msgType = (MessageType)BitConverter.ToUInt16(input, 5);
            IPAddress srcIp = new IPAddress(input.SubArray(7, 4));
            IPAddress dstIp = new IPAddress(input.SubArray(11, 4));
            byte frameCounter = input[15];
            UInt16 packetNumber = BitConverter.ToUInt16(input, 16);
            UInt16 crc16 = BitConverter.ToUInt16(input, input.Length - 2);

            if (input.SubArray(0, Prefix.Length).SequenceEqual(Prefix) == false)
            {
                return null;
            }

            if (Enum.IsDefined(typeof(MessageType), msgType) == false)
            {
                return null;
            }

            if (input.Length != MinLength + (frameCounter * MsgTypeToFrameLength(msgType)))
            {
                return null;
            }

            if(msgType == MessageType.UnknownByServerResponse)
            {
                if (frameCounter != 0)
                {
                    return null;
                }
            }

            EtherHlPacket newPacket = new EtherHlPacket(msgType, srcIp, dstIp, frameCounter, packetNumber, crc16);

            for (int i = 0; i < frameCounter; i++)
            {
                byte[] byteArray = input.SubArray(18 + i * MsgTypeToFrameLength(msgType), MsgTypeToFrameLength(msgType));

                IByteArraySerializableWithFixedLength frame;

                switch (msgType)
                {
                    case MessageType.CanFramesResponse:
                        {
                            frame = ObjDirCanFrame.TryBuildFromByteArray(byteArray);
                            break;
                        }
                    case MessageType.EchoResponse:
                        {
                            frame = EchoFrame.TryBuildFromByteArray(byteArray);
                            break;
                        }
                    case MessageType.Block256BytesResponse:
                        {
                            frame = Block256Bytes.TryBuildFromByteArray(byteArray);
                            break;
                        }
                    default:
                        {
                            frame = null;
                            break;
                        }
                }

                if (frame != null)
                {
                    newPacket.FrameList.Add(frame);
                }
                else
                {
                    return null;
                }
            }

            if (newPacket.HasCorrectCrc16() == false)
            {
                return null;
            }

            /* Building was only successful if this return is reached. */
            return newPacket;
        }


        public static int MsgTypeToFrameLength(MessageType msgType)
        {
            switch (msgType)
            {
                case MessageType.EchoRequest:
                    {
                        return EchoFrame.Length;
                    }
                case MessageType.EchoResponse:
                    {
                        return EchoFrame.Length;
                    }
                case MessageType.CanFramesRequest:
                    {
                        return ObjDirCanFrame.Length;
                    }
                case MessageType.CanFramesResponse:
                    {
                        return ObjDirCanFrame.Length;
                    }
                case MessageType.Block256BytesResponse:
                    {
                        return Block256Bytes.Length;
                    }
                case MessageType.UnknownByServerResponse:
                    {
                        return 0;
                    }
                case MessageType.NtpRequest:
                    {
                        return ObjDirCanFrame.Length;
                    }
                default:
                    {
                        throw new Exception(Visualization.ExceptionString + Environment.NewLine + MethodBase.GetCurrentMethod().ToString());
                    }
            }
        }

        public bool IsPossibleRxPacketTo(EtherHlPacket txPacket)
        {
            if ((PacketNumber != txPacket.PacketNumber)
                || !DstIp.GetAddressBytes().SequenceEqual(txPacket.SrcIp.GetAddressBytes())
                || !SrcIp.GetAddressBytes().SequenceEqual(txPacket.DstIp.GetAddressBytes())
                )
            {
                return false;
            }

            return true;
        }

    }
}
