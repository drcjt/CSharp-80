using System.Runtime.InteropServices;

namespace Interop
{
    public class Trsdos
    {
        [DllImport(Libraries.Runtime, EntryPoint = "SystemNative_Open")]
        internal static unsafe extern ushort Open(byte* fcb, byte* buffer);

        [DllImport(Libraries.Runtime, EntryPoint = "SystemNative_Close")]
        internal static unsafe extern ushort Close(byte* fcb);

        [DllImport(Libraries.Runtime, EntryPoint = "SystemNative_Read")]
        public static unsafe extern int Read(byte* fcb);
    }
}
