using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System
{
	internal static class ExceptionPolyfills
	{
		public static void ThrowIfNull([System.Diagnostics.CodeAnalysis.NotNull] object argument, [CallerArgumentExpression("argument")] string paramName = null)
		{
		}

		[System.Diagnostics.CodeAnalysis.DoesNotReturn]
		private static void ThrowArgumentNullException(string paramName)
		{
		}
	}
}
