using System;

namespace UnityAssetStudio.Exporters.Spine.Utility
{
    public static class ArrayUtility
    {
        //https://stackoverflow.com/questions/5132890/c-sharp-replace-bytes-in-byte#answer-56579565
        public static byte[] ReplaceBytes(byte[] src, byte[] search, byte[] repl)
        {
            if (repl == null)
                return src;
            int index = FindBytes(src, search);
            if (index < 0)
                return src;
            byte[] dst = new byte[src.Length - search.Length + repl.Length];
            Buffer.BlockCopy(src, 0, dst, 0, index);
            Buffer.BlockCopy(repl, 0, dst, index, repl.Length);
            Buffer.BlockCopy(
                src,
                index + search.Length,
                dst,
                index + repl.Length,
                src.Length - (index + search.Length)
            );
            return dst;
        }

        public static int FindBytes(byte[] src, byte[] find)
        {
            if (
                src == null
                || find == null
                || src.Length == 0
                || find.Length == 0
                || find.Length > src.Length
            )
                return -1;
            for (int i = 0; i < src.Length - find.Length + 1; i++)
            {
                if (src[i] == find[0])
                {
                    for (int m = 1; m < find.Length; m++)
                    {
                        if (src[i + m] != find[m])
                            break;
                        if (m == find.Length - 1)
                            return i;
                    }
                }
            }
            return -1;
        }
    }
}
