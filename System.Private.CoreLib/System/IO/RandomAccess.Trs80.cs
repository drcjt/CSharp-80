using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace System.IO
{
    public static partial class RandomAccess
    {
        internal static unsafe int ReadAtOffset(SafeFileHandle handle, Span<byte> buffer, int fileOffset)
        {
            if (handle.Position != fileOffset)
            {
                // TODO: seek to position
                //Interop.Trsdos.Seek();
            }

            // Read bytes
            int bytesRead = 0;
            while (bytesRead < buffer.Length)
            {
                int result = -1;
                fixed (byte* pFcb = &MemoryMarshal.GetReference(handle.FCB))
                {
                    result = Interop.Trsdos.Read(pFcb);
                }

                if (result == -1)
                {
                    break;
                }

                buffer[bytesRead++] = (byte)(result & 0x000000FF);
            }

            return bytesRead;
        }
    }
}
