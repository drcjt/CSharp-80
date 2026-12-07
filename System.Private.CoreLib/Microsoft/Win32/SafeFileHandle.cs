using System;

namespace Microsoft.Win32
{
    public sealed partial class SafeFileHandle : IDisposable
    {
        public void Dispose()
        {
            Close();
        }
    }
}
