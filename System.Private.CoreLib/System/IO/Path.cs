using System.Diagnostics.CodeAnalysis;

namespace System.IO
{
    public static partial class Path
    {
        /// <summary>
        /// Determines whether the specified file or directory exists.
        /// </summary>
        /// <returns>
        /// <see langword="true" /> if <paramref name="path" /> contains
        /// the name of an existing file or directory; otherwise, <see langword="false" />.
        /// This method also returns <see langword="false" /> if <paramref name="path" /> is <see langword="null" />,
        /// an invalid path, or a zero-length string. />.
        /// </returns>
        public static bool Exists([NotNullWhen(true)] string? path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            string? fullPath;
            try
            {
                fullPath = GetFullPath(path);
            }
            catch
            {
                return false;
            }

            bool result = ExistsCore(fullPath, out bool isDirectory);
            return result;
        }
    }
}
