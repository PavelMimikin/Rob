using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Immutable;

internal static class AllocFreeConcurrentStack<T> where T : notnull
{
	private const int MaxSize = 35;

	private static readonly Type s_typeOfT;

	private static Stack<RefAsValueType<T>> ThreadLocalStack => null;

	public static void TryAdd(T item)
	{
	}

	public static bool TryTake([MaybeNullWhen(false)] out T item)
	{
		item = default;
		return false;
	}
}
internal static class AllocFreeConcurrentStack
{
	[ThreadStatic]
	internal static Dictionary<Type, object>? t_stacks;
}
