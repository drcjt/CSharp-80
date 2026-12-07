using Microsoft.Win32;

namespace System.IO
{
    // Class for creating FileStream objects, and some basic file management
    // routines such as Delete, etc.
    public static partial class File
    {
        public static SafeFileHandle OpenHandle(string path)
        {
            return SafeFileHandle.OpenHandle(path);
        }
 
        public static byte[] ReadAllBytes(string path)
        {
            using (SafeFileHandle sfh = OpenHandle(path))
            {
                int fileLength = sfh.GetFileLength();
                byte[] bytes = new byte[fileLength];

                // This assumes files can't be altered whilst being read
                RandomAccess.ReadAtOffset(sfh, bytes.AsSpan(0, fileLength), 0);
                return bytes;
            }
        }
    }
}