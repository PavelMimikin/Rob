using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableInterlocked
	{
		public static bool Update<T>(ref T location, Func<T, T> transformer) where T : class
		{
			return false;
		}

		public static bool Update<T, TArg>(ref T location, Func<T, TArg, T> transformer, TArg transformerArgument) where T : class
		{
			return false;
		}

		[NullableContext(2)]
		public static bool Update<T>([Nullable(new byte[] { 0, 1 })] ref System.Collections.Immutable.ImmutableArray<T> location, [Nullable(new byte[] { 1, 0, 1, 0, 1 })] Func<System.Collections.Immutable.ImmutableArray<T>, System.Collections.Immutable.ImmutableArray<T>> transformer)
		{
			return false;
		}

		[NullableContext(2)]
		public static bool Update<T, TArg>([Nullable(new byte[] { 0, 1 })] ref System.Collections.Immutable.ImmutableArray<T> location, [Nullable(new byte[] { 1, 0, 1, 1, 0, 1 })] Func<System.Collections.Immutable.ImmutableArray<T>, TArg, System.Collections.Immutable.ImmutableArray<T>> transformer, [Nullable(1)] TArg transformerArgument)
		{
			return false;
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<T> InterlockedExchange<T>([Nullable(new byte[] { 0, 1 })] ref System.Collections.Immutable.ImmutableArray<T> location, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> value)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		[NullableContext(2)]
		public static System.Collections.Immutable.ImmutableArray<T> InterlockedCompareExchange<T>([Nullable(new byte[] { 0, 1 })] ref System.Collections.Immutable.ImmutableArray<T> location, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> value, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> comparand)
		{
			return default(System.Collections.Immutable.ImmutableArray<T>);
		}

		[NullableContext(2)]
		public static bool InterlockedInitialize<T>([Nullable(new byte[] { 0, 1 })] ref System.Collections.Immutable.ImmutableArray<T> location, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<T> value)
		{
			return false;
		}

		public static TValue GetOrAdd<TKey, TValue, TArg>(ref ImmutableDictionary<TKey, TValue> location, TKey key, Func<TKey, TArg, TValue> valueFactory, TArg factoryArgument)
		{
			return default(TValue);
		}

		public static TValue GetOrAdd<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, Func<TKey, TValue> valueFactory)
		{
			return default(TValue);
		}

		public static TValue GetOrAdd<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue value)
		{
			return default(TValue);
		}

		public static TValue AddOrUpdate<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, Func<TKey, TValue> addValueFactory, Func<TKey, TValue, TValue> updateValueFactory)
		{
			return default(TValue);
		}

		public static TValue AddOrUpdate<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue addValue, Func<TKey, TValue, TValue> updateValueFactory)
		{
			return default(TValue);
		}

		public static bool TryAdd<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue value)
		{
			return false;
		}

		public static bool TryUpdate<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue newValue, TValue comparisonValue)
		{
			return false;
		}

		public static bool TryRemove<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, [MaybeNullWhen(false)] out TValue value)
		{
			value = default(TValue);
			return false;
		}

		public static bool TryPop<T>(ref ImmutableStack<T> location, [MaybeNullWhen(false)] out T value)
		{
			value = default(T);
			return false;
		}

		public static void Push<T>(ref ImmutableStack<T> location, T value)
		{
		}

		public static bool TryDequeue<T>(ref ImmutableQueue<T> location, [MaybeNullWhen(false)] out T value)
		{
			value = default(T);
			return false;
		}

		public static void Enqueue<T>(ref ImmutableQueue<T> location, T value)
		{
		}
	}
}
