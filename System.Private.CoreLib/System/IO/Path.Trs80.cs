using Microsoft.Win32;

namespace System.IO
{
    public static partial class Path
    {
        // Expands the given path to a fully qualified path.
        public static string GetFullPath(string path)
        {
            ArgumentNullException.ThrowIfNull(path);

            return path;
        }

        private unsafe static bool ExistsCore(string fullPath, out bool isDirectory)
        {
            isDirectory = false;

            bool exists = false;
            if (SafeFileHandle.TryOpen(fullPath, out SafeFileHandle? handle))
            {
                exists = true;
                handle.Close();
            }

            return exists;
        }
    }
}
