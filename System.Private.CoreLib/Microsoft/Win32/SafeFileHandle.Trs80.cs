using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.Win32
{
    public sealed partial class SafeFileHandle : IDisposable
    {
        public byte[]? FCB { get; set; }
        internal byte[]? _buffer;
        internal int _lrl = 256;

        internal int Position => FCB[5] + (FCB[10] * _lrl);

        internal int _position = 0;

        public bool IsInvalid => FCB is null;

        public int GetFileLength()
        {
            byte byteOffsetInLastSector = FCB[8];
            int relativeRecordNumberOfLastSector = (FCB[12] | FCB[13] << 8);

            return (relativeRecordNumberOfLastSector * _lrl) + byteOffsetInLastSector;
        }

        public static SafeFileHandle OpenHandle(string path)
        {
            TryOpen(path, out SafeFileHandle? handle);

            // TODO: throw if file not opened successfully?

            return handle;
        }

        public static bool TryOpen(string path, [NotNullWhen(true)] out SafeFileHandle? handle)
        {
            handle = new()
            {
                FCB = CreateTrsdosFCBFromFilespec(path),
                _buffer = new byte[256]
            };

            ushort result;
            unsafe
            {
                fixed (byte* pFcb = &MemoryMarshal.GetReference(handle.FCB))
                fixed (byte* pDiskBuffer = &MemoryMarshal.GetReference(handle._buffer))
                {
                    result =  Interop.Trsdos.Open(pFcb, pDiskBuffer);
                }
            }

            return result == 0;
        }

        internal static byte[] CreateTrsdosFCBFromFilespec(string filespec)
        {
            const int MaxFileSpecLength = 32;

            if (MaxFileSpecLength < filespec.Length + 1)
                throw new ArgumentException("Destination is too small.");

            byte[] fcb = new byte[32];

            for (int i = 0; i < filespec.Length; i++)
                fcb[i] = (byte)filespec[i];

            fcb[filespec.Length] = 0x03;

            return fcb;
        }


        public void Close()
        {
            if (IsInvalid)
            {
                return;
            }

            unsafe
            {
                fixed (byte* pFcb = FCB)
                {
                    Interop.Trsdos.Close(pFcb);
                }
            }

            FCB = null;
            _buffer = null;
        }
    }
}
