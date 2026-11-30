using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class AllocFreeConcurrentStack<T>
	{
		private const int MaxSize = 35;

		private static readonly Type s_typeOfT;

		[Nullable(new byte[] { 1, 0, 1 })]
		private static Stack<RefAsValueType<T>> ThreadLocalStack
		{
			get
			{
				return null;
			}
		}

		public static void TryAdd(T item)
		{
		}

		public static bool TryTake([MaybeNullWhen(false)] out T item)
		{
			item = default(T);
			return false;
		}
	}
	internal static class AllocFreeConcurrentStack
	{
		[Nullable(new byte[] { 2, 1, 1 })]
		[ThreadStatic]
		internal static Dictionary<Type, object> t_stacks;
	}
}
