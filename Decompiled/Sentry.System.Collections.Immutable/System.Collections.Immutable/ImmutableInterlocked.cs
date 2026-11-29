using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Immutable;

internal static class ImmutableInterlocked
{
	public static bool Update<T>(ref T location, Func<T, T> transformer) where T : class
	{
		return false;
	}

	public static bool Update<T, TArg>(ref T location, Func<T, TArg, T> transformer, TArg transformerArgument) where T : class where TArg : notnull
	{
		return false;
	}

	public static bool Update<T>(ref ImmutableArray<T> location, Func<ImmutableArray<T>, ImmutableArray<T>> transformer)
	{
		return false;
	}

	public static bool Update<T, TArg>(ref ImmutableArray<T> location, Func<ImmutableArray<T>, TArg, ImmutableArray<T>> transformer, TArg transformerArgument)
	{
		return false;
	}

	public static ImmutableArray<T?> InterlockedExchange<T>(ref ImmutableArray<T> location, ImmutableArray<T> value)
	{
		return default;
	}

	public static ImmutableArray<T?> InterlockedCompareExchange<T>(ref ImmutableArray<T> location, ImmutableArray<T> value, ImmutableArray<T> comparand)
	{
		return default;
	}

	public static bool InterlockedInitialize<T>(ref ImmutableArray<T> location, ImmutableArray<T> value)
	{
		return false;
	}

	public static TValue GetOrAdd<TKey, TValue, TArg>(ref ImmutableDictionary<TKey, TValue> location, TKey key, Func<TKey, TArg, TValue> valueFactory, TArg factoryArgument) where TKey : notnull where TValue : notnull where TArg : notnull
	{
		return default;
	}

	public static TValue GetOrAdd<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, Func<TKey, TValue> valueFactory) where TKey : notnull where TValue : notnull
	{
		return default;
	}

	public static TValue GetOrAdd<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue value) where TKey : notnull where TValue : notnull
	{
		return default;
	}

	public static TValue AddOrUpdate<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, Func<TKey, TValue> addValueFactory, Func<TKey, TValue, TValue> updateValueFactory) where TKey : notnull where TValue : notnull
	{
		return default;
	}

	public static TValue AddOrUpdate<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue addValue, Func<TKey, TValue, TValue> updateValueFactory) where TKey : notnull where TValue : notnull
	{
		return default;
	}

	public static bool TryAdd<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue value) where TKey : notnull where TValue : notnull
	{
		return false;
	}

	public static bool TryUpdate<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, TValue newValue, TValue comparisonValue) where TKey : notnull where TValue : notnull
	{
		return false;
	}

	public static bool TryRemove<TKey, TValue>(ref ImmutableDictionary<TKey, TValue> location, TKey key, [MaybeNullWhen(false)] out TValue value) where TKey : notnull where TValue : notnull
	{
		value = default;
		return false;
	}

	public static bool TryPop<T>(ref ImmutableStack<T> location, [MaybeNullWhen(false)] out T value) where T : notnull
	{
		value = default;
		return false;
	}

	public static void Push<T>(ref ImmutableStack<T> location, T value) where T : notnull
	{
	}

	public static bool TryDequeue<T>(ref ImmutableQueue<T> location, [MaybeNullWhen(false)] out T value) where T : notnull
	{
		value = default;
		return false;
	}

	public static void Enqueue<T>(ref ImmutableQueue<T> location, T value) where T : notnull
	{
	}
}
