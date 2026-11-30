using System.Diagnostics.CodeAnalysis;

namespace System
{
	internal static class ThrowHelper
	{
		[DoesNotReturn]
		internal static void ThrowArgumentOutOfRangeException(System.ExceptionArgument argument)
		{
		}

		private static string GetArgumentName(System.ExceptionArgument argument)
		{
			return null;
		}
	}
}
