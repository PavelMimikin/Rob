using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections;

internal static class ThrowHelper
{
	[DoesNotReturn]
	internal static void ThrowKeyNotFound<TKey>(TKey key)
	{
	}

	[DoesNotReturn]
	internal static void ThrowDuplicateKey<TKey>(TKey key)
	{
	}

	[DoesNotReturn]
	internal static void ThrowConcurrentOperation()
	{
	}

	[DoesNotReturn]
	internal static void ThrowIndexArgumentOutOfRange()
	{
	}

	[DoesNotReturn]
	internal static void ThrowVersionCheckFailed()
	{
	}

	public static void ThrowIfNegative(int value, [CallerArgumentExpression("value")] string paramName = null)
	{
	}

	[DoesNotReturn]
	private static void ThrowNegative(int value, string paramName)
	{
	}
}
