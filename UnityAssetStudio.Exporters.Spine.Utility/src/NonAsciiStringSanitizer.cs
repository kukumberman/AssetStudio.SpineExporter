using System;
using System.Collections.Generic;
using System.Text;

namespace UnityAssetStudio.Exporters.Spine.Utility
{
    public sealed class NonAsciiStringSanitizer : IStringSanitizer
    {
        public const char kDefaultDelimiter = ';';

        private static char[] s_CharArray = new char[1];

        private readonly char _delimiter;

        public NonAsciiStringSanitizer()
        {
            _delimiter = kDefaultDelimiter;
        }

        public NonAsciiStringSanitizer(char delimiter)
        {
            _delimiter = delimiter;
        }

        string IStringSanitizer.Encode(string value)
        {
            if (value.IndexOf(_delimiter) != -1)
            {
                throw new InvalidOperationException();
            }

            var sb = new StringBuilder(100);

            foreach (char c in value)
            {
                if (c <= 127)
                {
                    sb.Append(c);
                }
                else
                {
                    WriteNonAscii(sb, c, _delimiter);
                }
            }

            return sb.ToString();
        }

        string IStringSanitizer.Decode(string value)
        {
            var sb = new StringBuilder(100);

            var inside = false;

            var list = new List<char>();

            foreach (char c in value)
            {
                if (c == _delimiter)
                {
                    inside = !inside;

                    if (inside)
                    {
                        list.Clear();
                    }
                    else
                    {
                        var hex = new string(list.ToArray());
                        var str = HexToNonAscii(hex);
                        sb.Append(str);
                    }
                }
                else
                {
                    if (inside)
                    {
                        list.Add(c);
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
            }

            return sb.ToString();
        }

        private static void WriteNonAscii(StringBuilder sb, char c, char delimiter)
        {
            s_CharArray[0] = c;
            byte[] utf8Bytes = Encoding.UTF8.GetBytes(s_CharArray);

            sb.Append(delimiter);

            foreach (byte b in utf8Bytes)
            {
                var hex = b.ToString("X2");
                sb.Append(hex);
            }

            sb.Append(delimiter);
        }

        private static string HexToNonAscii(string hex)
        {
            var bytes = HexStringToByteArray(hex);
            var str = Encoding.UTF8.GetString(bytes);
            return str;
        }

        private static byte[] HexStringToByteArray(string hex)
        {
            if (hex.Length % 2 != 0)
            {
                throw new ArgumentException("Hex string must have an even length.");
            }

            byte[] bytes = new byte[hex.Length / 2];

            for (int i = 0; i < bytes.Length; i++)
            {
                string byteValue = hex.Substring(i * 2, 2);
                bytes[i] = Convert.ToByte(byteValue, 16);
            }

            return bytes;
        }
    }
}
