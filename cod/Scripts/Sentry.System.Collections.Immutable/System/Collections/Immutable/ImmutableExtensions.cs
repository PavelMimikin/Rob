using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableExtensions
	{
		private class ListOfTWrapper<T> : IOrderedCollection<T>, IEnumerable<T>, IEnumerable
		{
			private readonly IList<T> _collection;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public T this[int index]
			{
				get
				{
					return default(T);
				}
			}

			internal ListOfTWrapper(IList<T> collection)
			{
			}

			public IEnumerator<T> GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private class FallbackWrapper<T> : IOrderedCollection<T>, IEnumerable<T>, IEnumerable
		{
			private readonly IEnumerable<T> _sequence;

			private IList<T> _collection;

			public int Count
			{
				get
				{
					return 0;
				}
			}

			public T this[int index]
			{
				get
				{
					return default(T);
				}
			}

			internal FallbackWrapper(IEnumerable<T> sequence)
			{
			}

			public IEnumerator<T> GetEnumerator()
			{
				return null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[NullableContext(2)]
		internal static bool IsValueType<T>()
		{
			return false;
		}

		internal static IOrderedCollection<T> AsOrderedCollection<T>(this IEnumerable<T> sequence)
		{
			return null;
		}

		internal static void ClearFastWhenEmpty<T>(this Stack<T> stack)
		{
		}

		internal static DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerableDisposable<T, TEnumerator>(this IEnumerable<T> enumerable) where TEnumerator : struct, IStrongEnumerator<T>, IEnumerator<T>
		{
			return default(DisposableEnumeratorAdapter<T, TEnumerator>);
		}

		internal static bool TryGetCount<T>(this IEnumerable<T> sequence, out int count)
		{
			count = default(int);
			return false;
		}

		internal static bool TryGetCount<T>(this IEnumerable sequence, out int count)
		{
			count = default(int);
			return false;
		}

		internal static int GetCount<T>(ref IEnumerable<T> sequence)
		{
			return 0;
		}

		internal static bool TryCopyTo<T>(this IEnumerable<T> sequence, T[] array, int arrayIndex)
		{
			return false;
		}

		internal static T[] ToArray<T>(this IEnumerable<T> sequence, int count)
		{
			return null;
		}
	}
}
