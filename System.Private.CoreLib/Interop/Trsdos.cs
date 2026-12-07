using System.Runtime.InteropServices;

namespace Interop
{
    internal static class Trsdos
    {
        [DllImport(Libraries.Runtime, EntryPoint = "SystemNative_Open")]
        internal static unsafe extern ushort Open(byte* fcb, byte* buffer);

        [DllImport(Libraries.Runtime, EntryPoint = "SystemNative_Close")]
        internal static unsafe extern ushort Close(byte* fcb);

        [DllImport(Libraries.Runtime, EntryPoint = "SystemNative_Read")]
        internal static unsafe extern int Read(byte* fcb);
    }
}
