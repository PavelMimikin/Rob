using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ImmutableArrayExtensions
	{
		[CompilerGenerated]
		private sealed class _003CSelectManyIterator_003Ed__36<TSource, TCollection, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TResult _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private System.Collections.Immutable.ImmutableArray<TSource> immutableArray;

			public System.Collections.Immutable.ImmutableArray<TSource> _003C_003E3__immutableArray;

			private Func<TSource, IEnumerable<TCollection>> collectionSelector;

			public Func<TSource, IEnumerable<TCollection>> _003C_003E3__collectionSelector;

			private Func<TSource, TCollection, TResult> resultSelector;

			public Func<TSource, TCollection, TResult> _003C_003E3__resultSelector;

			private TSource[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private TSource _003Citem_003E5__4;

			private IEnumerator<TCollection> _003C_003E7__wrap4;

			TResult IEnumerator<TResult>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(TResult);
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSelectManyIterator_003Ed__36(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<TResult> IEnumerable<TResult>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public static IEnumerable<TResult> Select<T, TResult>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, TResult> selector)
		{
			return null;
		}

		public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			return null;
		}

		public static IEnumerable<T> Where<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			return null;
		}

		[NullableContext(2)]
		public static bool Any<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return false;
		}

		public static bool Any<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			return false;
		}

		public static bool All<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			return false;
		}

		[NullableContext(0)]
		public static bool SequenceEqual<TDerived, TBase>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<TBase> immutableArray, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TDerived> items, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TBase> comparer = null) where TDerived : TBase
		{
			return false;
		}

		public static bool SequenceEqual<TDerived, TBase>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<TBase> immutableArray, IEnumerable<TDerived> items, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TBase> comparer = null) where TDerived : TBase
		{
			return false;
		}

		public static bool SequenceEqual<TDerived, TBase>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<TBase> immutableArray, [Nullable(new byte[] { 0, 1 })] System.Collections.Immutable.ImmutableArray<TDerived> items, Func<TBase, TBase, bool> predicate) where TDerived : TBase
		{
			return false;
		}

		[NullableContext(2)]
		public static T Aggregate<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, [Nullable(1)] Func<T, T, T> func)
		{
			return default(T);
		}

		public static TAccumulate Aggregate<TAccumulate, T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func)
		{
			return default(TAccumulate);
		}

		public static TResult Aggregate<TAccumulate, TResult, T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func, Func<TAccumulate, TResult> resultSelector)
		{
			return default(TResult);
		}

		public static T ElementAt<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, int index)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T ElementAtOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, int index)
		{
			return default(T);
		}

		public static T First<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			return default(T);
		}

		public static T First<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T FirstOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T FirstOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, [Nullable(1)] Func<T, bool> predicate)
		{
			return default(T);
		}

		public static T Last<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return default(T);
		}

		public static T Last<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T LastOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T LastOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, [Nullable(1)] Func<T, bool> predicate)
		{
			return default(T);
		}

		public static T Single<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return default(T);
		}

		public static T Single<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, bool> predicate)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T SingleOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T SingleOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, [Nullable(1)] Func<T, bool> predicate)
		{
			return default(T);
		}

		public static Dictionary<TKey, T> ToDictionary<TKey, T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, TKey> keySelector)
		{
			return null;
		}

		public static Dictionary<TKey, TElement> ToDictionary<TKey, TElement, T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector)
		{
			return null;
		}

		public static Dictionary<TKey, T> ToDictionary<TKey, T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> comparer)
		{
			return null;
		}

		public static Dictionary<TKey, TElement> ToDictionary<TKey, TElement, T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, [Nullable(new byte[] { 2, 1 })] IEqualityComparer<TKey> comparer)
		{
			return null;
		}

		public static T[] ToArray<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> immutableArray)
		{
			return null;
		}

		public static T First<T>(this System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T FirstOrDefault<T>([Nullable(1)] this System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
			return default(T);
		}

		public static T Last<T>(this System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
			return default(T);
		}

		[NullableContext(2)]
		public static T LastOrDefault<T>([Nullable(1)] this System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
			return default(T);
		}

		public static bool Any<T>(this System.Collections.Immutable.ImmutableArray<T>.Builder builder)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CSelectManyIterator_003Ed__36<, , >))]
		private static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(this System.Collections.Immutable.ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			return null;
		}
	}
}
