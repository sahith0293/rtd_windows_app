// PrivateConfig.cs
using System;
using System.Text;

namespace EngineeringTool
{
    public class PrivateConfig
    {
        public string DeviceType { get; set; }
        public string Version { get; set; }
        public byte SensorType { get; set; }
        public bool IsPT1000 { get; set; }
        public byte NoOfWires { get; set; }
        public float Temp1Offset { get; set; }
        public float Temp2Offset { get; set; }

        public static PrivateConfig ParseFetchResponse(byte[] buffer, int count)
        {
            if (count < 24)
                throw new ArgumentException("Need 24 bytes (23 data + 1 CRC)");

            // Optional: verify CRC
            byte receivedCrc = buffer[23];
            byte calculatedCrc = Crc8.Calculate(buffer, 0, 23);
            if (receivedCrc != calculatedCrc)
            {
                // Log or throw, but still parse
            }

            return new PrivateConfig
            {
                DeviceType = $"0x{buffer[0]:X2} 0x{buffer[1]:X2}",
                Version = $"{buffer[2]}.{buffer[3]}",
                SensorType = buffer[8],
                IsPT1000 = buffer[9] != 0,
                NoOfWires = buffer[10],
                Temp1Offset = BitConverter.ToSingle(buffer, 11),
                Temp2Offset = BitConverter.ToSingle(buffer, 15)
            };
        }

        public byte[] BuildSavePacket()
        {
            // Header: 8 bytes (CA A0 01 00 00 00 00 00)
            var header = new byte[] { 0xCA, 0xA0, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00 };
            // Tag: "pri" = 3 bytes
            var priTag = Encoding.ASCII.GetBytes("pri");

            // ✅ LITTLE-ENDIAN FLOATS (device expects this)
            byte[] temp1Bytes = BitConverter.GetBytes(Temp1Offset);
            byte[] temp2Bytes = BitConverter.GetBytes(Temp2Offset);

            // Build 26-byte payload (bytes 0 to 25)
            var payload = new byte[26];

            // Copy header (0-7)
            Buffer.BlockCopy(header, 0, payload, 0, 8);
            // Copy "pri" tag (8-10)
            Buffer.BlockCopy(priTag, 0, payload, 8, 3);
            // Config bytes (11-13)
            payload[11] = SensorType;
            payload[12] = IsPT1000 ? (byte)1 : (byte)0;
            payload[13] = NoOfWires;
            // Temp1 Offset (14-17) - little-endian
            Buffer.BlockCopy(temp1Bytes, 0, payload, 14, 4);
            // Temp2 Offset (18-21) - little-endian
            Buffer.BlockCopy(temp2Bytes, 0, payload, 18, 4);
            // Bytes 22-25 = reserved (already 0)

            // Calculate CRC over 26-byte payload
            byte crc = Crc8.Calculate(payload, 0, 26);

            // Final packet = 27 bytes (26 payload + 1 CRC)
            var packet = new byte[27];
            Buffer.BlockCopy(payload, 0, packet, 0, 26);
            packet[26] = crc;

            return packet;
        }
    }
}