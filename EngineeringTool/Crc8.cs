// Crc8.cs
using System;

namespace EngineeringTool
{
    public static class Crc8
    {
        public static byte Calculate(byte[] data)
        {
            return Calculate(data, 0, data.Length);
        }

        public static byte Calculate(byte[] data, int offset, int count)
        {
            byte crc = 0x00;
            for (int i = 0; i < count; i++)
            {
                crc ^= data[offset + i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x80) != 0)
                        crc = (byte)((crc << 1) ^ 0x07);
                    else
                        crc <<= 1;
                }
            }
            return crc;
        }
    }
}