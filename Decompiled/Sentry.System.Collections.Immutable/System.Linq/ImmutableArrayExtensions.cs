using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Linq;

internal static class ImmutableArrayExtensions
{
	[CompilerGenerated]
	private sealed class _003CSelectManyIterator_003Ed__36<TSource, TCollection, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IEnumerator, IDisposable where TSource : notnull where TCollection : notnull where TResult : notnull
	{
		private int _003C_003E1__state;

		private TResult _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private ImmutableArray<TSource> immutableArray;

		public ImmutableArray<TSource> _003C_003E3__immutableArray;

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
				return default;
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

	public static IEnumerable<TResult> Select<T, TResult>(this ImmutableArray<T> immutableArray, Func<T, TResult> selector) where T : notnull where TResult : notnull
	{
		return null;
	}

	public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) where TSource : notnull where TCollection : notnull where TResult : notnull
	{
		return null;
	}

	public static IEnumerable<T> Where<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate) where T : notnull
	{
		return null;
	}

	public static bool Any<T>(this ImmutableArray<T> immutableArray)
	{
		return false;
	}

	public static bool Any<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate) where T : notnull
	{
		return false;
	}

	public static bool All<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate) where T : notnull
	{
		return false;
	}

	public static bool SequenceEqual<TDerived, TBase>(this ImmutableArray<TBase> immutableArray, ImmutableArray<TDerived> items, IEqualityComparer<TBase>? comparer = null) where TDerived : TBase
	{
		return false;
	}

	public static bool SequenceEqual<TDerived, TBase>(this ImmutableArray<TBase> immutableArray, IEnumerable<TDerived> items, IEqualityComparer<TBase>? comparer = null) where TDerived : notnull, TBase where TBase : notnull
	{
		return false;
	}

	public static bool SequenceEqual<TDerived, TBase>(this ImmutableArray<TBase> immutableArray, ImmutableArray<TDerived> items, Func<TBase, TBase, bool> predicate) where TDerived : notnull, TBase where TBase : notnull
	{
		return false;
	}

	public static T? Aggregate<T>(this ImmutableArray<T> immutableArray, Func<T, T, T> func)
	{
		return default;
	}

	public static TAccumulate Aggregate<TAccumulate, T>(this ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func) where TAccumulate : notnull where T : notnull
	{
		return default;
	}

	public static TResult Aggregate<TAccumulate, TResult, T>(this ImmutableArray<T> immutableArray, TAccumulate seed, Func<TAccumulate, T, TAccumulate> func, Func<TAccumulate, TResult> resultSelector) where TAccumulate : notnull where TResult : notnull where T : notnull
	{
		return default;
	}

	public static T ElementAt<T>(this ImmutableArray<T> immutableArray, int index) where T : notnull
	{
		return default;
	}

	public static T? ElementAtOrDefault<T>(this ImmutableArray<T> immutableArray, int index)
	{
		return default;
	}

	public static T First<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate) where T : notnull
	{
		return default;
	}

	public static T First<T>(this ImmutableArray<T> immutableArray) where T : notnull
	{
		return default;
	}

	public static T? FirstOrDefault<T>(this ImmutableArray<T> immutableArray)
	{
		return default;
	}

	public static T? FirstOrDefault<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
	{
		return default;
	}

	public static T Last<T>(this ImmutableArray<T> immutableArray) where T : notnull
	{
		return default;
	}

	public static T Last<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate) where T : notnull
	{
		return default;
	}

	public static T? LastOrDefault<T>(this ImmutableArray<T> immutableArray)
	{
		return default;
	}

	public static T? LastOrDefault<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
	{
		return default;
	}

	public static T Single<T>(this ImmutableArray<T> immutableArray) where T : notnull
	{
		return default;
	}

	public static T Single<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate) where T : notnull
	{
		return default;
	}

	public static T? SingleOrDefault<T>(this ImmutableArray<T> immutableArray)
	{
		return default;
	}

	public static T? SingleOrDefault<T>(this ImmutableArray<T> immutableArray, Func<T, bool> predicate)
	{
		return default;
	}

	public static Dictionary<TKey, T> ToDictionary<TKey, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector) where TKey : notnull where T : notnull
	{
		return null;
	}

	public static Dictionary<TKey, TElement> ToDictionary<TKey, TElement, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector) where TKey : notnull where TElement : notnull where T : notnull
	{
		return null;
	}

	public static Dictionary<TKey, T> ToDictionary<TKey, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer) where TKey : notnull where T : notnull
	{
		return null;
	}

	public static Dictionary<TKey, TElement> ToDictionary<TKey, TElement, T>(this ImmutableArray<T> immutableArray, Func<T, TKey> keySelector, Func<T, TElement> elementSelector, IEqualityComparer<TKey>? comparer) where TKey : notnull where TElement : notnull where T : notnull
	{
		return null;
	}

	public static T[] ToArray<T>(this ImmutableArray<T> immutableArray) where T : notnull
	{
		return null;
	}

	public static T First<T>(this ImmutableArray<T>.Builder builder) where T : notnull
	{
		return default;
	}

	public static T? FirstOrDefault<T>(this ImmutableArray<T>.Builder builder)
	{
		return default;
	}

	public static T Last<T>(this ImmutableArray<T>.Builder builder) where T : notnull
	{
		return default;
	}

	public static T? LastOrDefault<T>(this ImmutableArray<T>.Builder builder)
	{
		return default;
	}

	public static bool Any<T>(this ImmutableArray<T>.Builder builder) where T : notnull
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CSelectManyIterator_003Ed__36<, , >))]
	private static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(this ImmutableArray<TSource> immutableArray, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) where TSource : notnull where TCollection : notnull where TResult : notnull
	{
		return null;
	}
}
