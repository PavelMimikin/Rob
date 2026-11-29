using System;
using System.Collections.Generic;
using System.Threading;

namespace Sentry.Internal.Extensions;

internal static class MiscExtensions
{
	private static readonly TimeSpan MaxTimeout;

	public static TOut Pipe<TIn, TOut>(this TIn input, Func<TIn, TOut> pipe) where TIn : notnull where TOut : notnull
	{
		return default;
	}

	public static T? NullIfDefault<T>(this T value) where T : struct
	{
		return null;
	}

	public static string ToHexString(this long l, bool upperCase = false)
	{
		return null;
	}

	public static string ToHexString(this byte[] bytes, bool upperCase = false)
	{
		return null;
	}

	public static string ToHexString(this Span<byte> bytes, bool upperCase = false)
	{
		return null;
	}

	public static string ToHexString(this ReadOnlySpan<byte> bytes, bool upperCase = false)
	{
		return null;
	}

	public static void CancelAfterSafe(this CancellationTokenSource cts, TimeSpan timeout)
	{
	}

	public static bool IsNull(this object? o)
	{
		return false;
	}

	public static void Add<TKey, TValue>(this ICollection<KeyValuePair<TKey, TValue>> collection, TKey key, TValue value) where TKey : notnull where TValue : notnull
	{
	}

	internal static string GetRawMessage(this AggregateException exception)
	{
		return null;
	}
}
