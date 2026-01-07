using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Collections;
namespace IntelligentGateway.Tools
{
    public class UTools
    {
        public static int CredNumber = 0;
        public static int GetCredNumber()
        {
            if (CredNumber > int.MaxValue) CredNumber = 1;
            return Interlocked.Add(ref CredNumber, 1);
           
        }
        public static  byte[] GetCredNumByte()
        {
            int temp = GetCredNumber();
            byte[] result = BitConverter.GetBytes(temp);
            return result;
        }
        public static string ToHexs(byte[] data, string spit = ",")
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sb.Append(data[i].ToString("X2"));

                sb.Append(spit);
            }
            string str = sb.ToString();
            if (str.Equals("")) return "";
            return str = string.IsNullOrEmpty(spit) ? str : str.Substring(0, str.Length - 1);
        }
        public static byte[] ComputeCrc16(byte[] bytes)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < bytes.Length; i++)
            {
                crc = (ushort)(crc ^ bytes[i]);
                for (int j = 0; j < 8; j++)
                {
                    crc = (crc & 0x0001) != 0 ? (ushort)((crc >> 1) ^ 0xA001) : (ushort)(crc >> 1);
                }
            }

            return BitConverter.GetBytes(crc);
        }
        public static string MD5(string str)
        {
            //微软md5方法参考return FormsAuthentication.HashPasswordForStoringInConfigFile(str, "md5");
            byte[] b = Encoding.Default.GetBytes(str);
            b = new MD5CryptoServiceProvider().ComputeHash(b);
            string ret = "";
            for (int i = 0; i < b.Length; i++)
                ret += b[i].ToString("x").PadLeft(2, '0'); //转成16进制，如果小于2位用0补充
            return ret;
        }
        public static DateTime ConvertTimestampToDate(long timestamp)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return epoch.AddSeconds(timestamp).ToLocalTime();
        }
        public static StringCollection MakeFloorDataFromField(string floorData)
        {
            StringCollection strColData = new StringCollection();
            if (floorData.Length != 16) return strColData;
            byte[] byfloorData = new byte[8];
            int k = 0;
            char[] cfloorData = floorData.ToCharArray();
           // for (int i = 0; i < cfloorData.Length; i += 2)
           for (int i = cfloorData.Length-1; i >=0; i-= 2)
           {
                try
                {
                    byfloorData[k] = Convert.ToByte(cfloorData[i-1] + "" + cfloorData[i], 16);
                    k++;
                }
                catch (Exception e) { System.Diagnostics.Debug.WriteLine("MakeFloorDataFromField:" + e.ToString()); }

            }
            //byfloorData = byfloorData.Reverse().ToArray();
            BitArray bitArray = new BitArray(byfloorData);
            for (int i = 0; i < bitArray.Length; i++)
            {
                if (bitArray.Get(i))
                {                     
                   strColData.Add((i+1).ToString());                  
                }
            }
            return strColData;
        }

        public static byte[] HexStringToByteArray(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                throw new ArgumentException("Hex string is null or empty", nameof(hex));

            if (hex.Length % 2 != 0)
                throw new ArgumentException("Hex string has invalid length", nameof(hex));

            byte[] result = new byte[hex.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                string hexChar = hex.Substring(i * 2, 2);
                result[i] = Convert.ToByte(hexChar, 16);
            }
            return result;
        }

        public static int ByteToInt(byte[] byteArray)
        {

            int decimalValue = 0;
            for (int i = 0; i < byteArray.Length; i++)
            {
                decimalValue += byteArray[i] << 8 * (byteArray.Length - 1 - i);
            }
            return decimalValue;
        }

        #region CRC校验
        public static byte[] Crc18(byte[] buffer, int start = 0, int len = 0)
        {
            if (buffer == null || buffer.Length == 0) return null;
            if (start < 0) return null;
            if (len == 0) len = buffer.Length - start;
            int length = start + len;
            if (length > buffer.Length) return null;
            ushort crc = 0xFFFF;// Initial value
            for (int i = start; i < length; i++)
            {
                crc ^= buffer[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 1) > 0)
                        crc = (ushort)((crc >> 1) ^ 0xA001);// 0xA001 = reverse 0x8005
                    else
                        crc = (ushort)(crc >> 1);
                }
            }
            byte[] ret = BitConverter.GetBytes(crc);
            Array.Reverse(ret);
            return ret;
        }
        #endregion

        #region 异或校验
        public static byte[] XORCheck(byte[] buffer)
        {
            if (buffer == null || buffer.Length == 0) return null;
            ushort crc = 0x3030;// Initial value
            for (int i = 0; i < buffer.Length; i++)
            {
                crc ^= buffer[i];
            }
            byte[] ret = BitConverter.GetBytes(crc);
            Array.Reverse(ret);
            return ret;
        }
        #endregion

        public static string ByteToAscii(byte[] byteArray)
        {
            string asciiString = Encoding.ASCII.GetString(byteArray);
            return asciiString;
        }

        public static byte[] AsciiToByte(string str)
        {
           return Encoding.UTF8.GetBytes(str);
        }
    }
}
