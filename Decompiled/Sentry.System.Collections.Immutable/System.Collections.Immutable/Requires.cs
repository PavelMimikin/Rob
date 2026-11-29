using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable;

internal static class Requires
{
	[DebuggerStepThrough]
	public static void NotNull<T>([ValidatedNotNull] T value, string? parameterName) where T : class
	{
	}

	[DebuggerStepThrough]
	public static T NotNullPassthrough<T>([ValidatedNotNull] T value, string? parameterName) where T : class
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void NotNullAllowStructs<T>([ValidatedNotNull] T value, string? parameterName)
	{
	}

	[DebuggerStepThrough]
	private static void FailArgumentNullException(string? parameterName)
	{
	}

	[DebuggerStepThrough]
	public static void Range(bool condition, string? parameterName, string? message = null)
	{
	}

	[DebuggerStepThrough]
	public static void FailRange(string? parameterName, string? message = null)
	{
	}

	[DebuggerStepThrough]
	public static void Argument(bool condition, string? parameterName, string? message)
	{
	}

	[DebuggerStepThrough]
	public static void Argument(bool condition)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerStepThrough]
	public static void FailObjectDisposed<TDisposed>(TDisposed disposed) where TDisposed : notnull
	{
	}
}
