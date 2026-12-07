using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Win32
{
    public sealed partial class SafeFileHandle : IDisposable
    {
        public int GetFileLength() => -1;

        public static SafeFileHandle OpenHandle(string path)
        {
            throw new PlatformNotSupportedException();
        }

        public void Close()
        {
            throw new PlatformNotSupportedException();
        }
    }
}
