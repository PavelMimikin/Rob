using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Sentry.Internal.Extensions
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class MiscExtensions
	{
		private static readonly TimeSpan MaxTimeout;

		public static TOut Pipe<TIn, TOut>(this TIn input, Func<TIn, TOut> pipe)
		{
			return default(TOut);
		}

		[NullableContext(0)]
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

		[NullableContext(0)]
		public static string ToHexString(this Span<byte> bytes, bool upperCase = false)
		{
			return null;
		}

		[NullableContext(0)]
		public static string ToHexString(this ReadOnlySpan<byte> bytes, bool upperCase = false)
		{
			return null;
		}

		public static void CancelAfterSafe(this CancellationTokenSource cts, TimeSpan timeout)
		{
		}

		[NullableContext(2)]
		public static bool IsNull(this object o)
		{
			return false;
		}

		public static void Add<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this ICollection<KeyValuePair<TKey, TValue>> collection, TKey key, TValue value)
		{
		}

		internal static string GetRawMessage(this AggregateException exception)
		{
			return null;
		}
	}
}
