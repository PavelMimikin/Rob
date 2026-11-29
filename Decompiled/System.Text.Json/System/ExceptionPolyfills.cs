using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System;

internal static class ExceptionPolyfills
{
	public static void ThrowIfNull([NotNull] object argument, [CallerArgumentExpression("argument")] string paramName = null)
	{
	}

	[DoesNotReturn]
	private static void ThrowArgumentNullException(string paramName)
	{
	}
}
