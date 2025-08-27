using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UnityAssetStudio.Exporters.Spine.Utility
{
    public sealed class Base64StringSanitizer : IStringSanitizer
    {
        private static readonly Dictionary<char, char> s_Entries = new Dictionary<char, char>()
        {
            { '/', '-' },
        };

        private static readonly Dictionary<char, char> s_ReversedEntries = s_Entries.ToDictionary(
            x => x.Value,
            x => x.Key
        );

        string IStringSanitizer.Encode(string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            string base64 = Convert.ToBase64String(bytes);

            var sb = new StringBuilder(base64);

            foreach (var kvp in s_Entries)
            {
                sb.Replace(kvp.Key, kvp.Value);
            }

            var str = sb.ToString();

            return str;
        }

        string IStringSanitizer.Decode(string value)
        {
            var sb = new StringBuilder(value);

            foreach (var kvp in s_ReversedEntries)
            {
                sb.Replace(kvp.Key, kvp.Value);
            }

            var bytes = Convert.FromBase64String(sb.ToString());

            var str = Encoding.UTF8.GetString(bytes);

            return str;
        }
    }
}
