using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

internal static class ArgumentNullExceptionExtensions
{
	extension(ArgumentNullException)
	{
		public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression("argument")] string? paramName = null)
		{
		}
	}

	[DoesNotReturn]
	private static void Throw(string? paramName)
	{
	}
}
