using System.Diagnostics.CodeAnalysis;

namespace System;

internal static class ThrowHelper
{
	[DoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
	{
	}

	private static string GetArgumentName(ExceptionArgument argument)
	{
		return null;
	}
}
