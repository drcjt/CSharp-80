using System.Diagnostics.CodeAnalysis;

namespace System
{
    public class ArgumentNullException : ArgumentException
    {
        public ArgumentNullException() { }
        public ArgumentNullException(string? message) : base(message)
        {
        }

        public static void ThrowIfNull([NotNull] object? argument, string? paramName = null)
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }
        }

        internal static void Throw(string? paramName) =>
            throw new ArgumentNullException(paramName);
    }
}
