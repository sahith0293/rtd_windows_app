// PublicConfig.cs
using System;
using System.Text;

namespace PublicConfigTool
{
    public class PublicConfig
    {
        public string DeviceType { get; set; } = "";
        public string Version { get; set; } = "";
        public ushort DeviceId { get; set; }
        public uint SleepTime { get; set; }
        public byte TxPower { get; set; }
        public byte DataRate { get; set; }

        public byte[] BuildSavePacket()
        {
            var header = new byte[] { 0xCA, 0xA0, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00 };
            var pubTag = Encoding.ASCII.GetBytes("pub"); // 3 bytes

            byte[] devIdBytes = BitConverter.GetBytes(DeviceId);
            if (BitConverter.IsLittleEndian) Array.Reverse(devIdBytes);

            byte[] sleepBytes = BitConverter.GetBytes(SleepTime);
            if (BitConverter.IsLittleEndian) Array.Reverse(sleepBytes);

            // Payload: 8 (header) + 3 (pub) + 2 (devId) + 4 (reserved) + 4 (sleep) + 1 (tx) + 1 (dr) + 4 (reserved) = 27 bytes
            var payload = new byte[27];
            Buffer.BlockCopy(header, 0, payload, 0, 8);
            Buffer.BlockCopy(pubTag, 0, payload, 8, 3);
            Buffer.BlockCopy(devIdBytes, 0, payload, 11, 2);
            // [13-16]: reserved (4 bytes) → already 0
            Buffer.BlockCopy(sleepBytes, 0, payload, 17, 4);
            payload[21] = TxPower;
            payload[22] = DataRate;
            // [23-26]: reserved (4 bytes) → already 0

            byte crc = Crc8.Calculate(payload);
            var packet = new byte[28];
            Buffer.BlockCopy(payload, 0, packet, 0, 27);
            packet[27] = crc;
            return packet;
        }

        public static PublicConfig ParseFetchResponse(byte[] data)
        {
            if (data.Length < 25) throw new ArgumentException("Response too short");

            string devType = Encoding.ASCII.GetString(data, 0, 2);
            string version = Encoding.ASCII.GetString(data, 2, 2);

            ushort devId = BitConverter.ToUInt16(data, 6);
            if (BitConverter.IsLittleEndian) devId = (ushort)((devId << 8) | (devId >> 8));

            uint sleep = BitConverter.ToUInt32(data, 12);
            if (BitConverter.IsLittleEndian) sleep = SwapBytes(sleep);

            byte txPower = data[16];
            byte dataRate = data[17];

            return new PublicConfig
            {
                DeviceType = devType,
                Version = version,
                DeviceId = devId,
                SleepTime = sleep,
                TxPower = txPower,
                DataRate = dataRate
            };
        }

        private static uint SwapBytes(uint value)
        {
            return (uint)(
                ((value & 0x000000FF) << 24) |
                ((value & 0x0000FF00) << 8) |
                ((value & 0x00FF0000) >> 8) |
                ((value & 0xFF000000) >> 24)
            );
        }
    }
}