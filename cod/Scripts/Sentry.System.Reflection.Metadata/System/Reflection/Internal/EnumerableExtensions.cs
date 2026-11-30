using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class EnumerableExtensions
	{
		[CompilerGenerated]
		private sealed class _003CSelect_003Ed__1<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TResult _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private IEnumerable<TSource> source;

			public IEnumerable<TSource> _003C_003E3__source;

			private Func<TSource, TResult> selector;

			public Func<TSource, TResult> _003C_003E3__selector;

			private IEnumerator<TSource> _003C_003E7__wrap1;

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
			public _003CSelect_003Ed__1(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass3_0<T>
		{
			public Comparison<T> comparison;

			public List<T> source;

			internal int _003COrderBy_003Eb__0(int left, int right)
			{
				return 0;
			}
		}

		[CompilerGenerated]
		private sealed class _003COrderBy_003Ed__3<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Comparison<T> comparison;

			public Comparison<T> _003C_003E3__comparison;

			private List<T> source;

			public List<T> _003C_003E3__source;

			private _003C_003Ec__DisplayClass3_0<T> _003C_003E8__1;

			private int[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(T);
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
			public _003COrderBy_003Ed__3(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[NullableContext(2)]
		public static T FirstOrDefault<T>([Nullable(new byte[] { 0, 1 })] this System.Collections.Immutable.ImmutableArray<T> collection, [Nullable(1)] Func<T, bool> predicate)
		{
			return default(T);
		}

		[IteratorStateMachine(typeof(_003CSelect_003Ed__1<, >))]
		public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
		{
			return null;
		}

		public static T Last<T>(this System.Collections.Immutable.ImmutableArray<T>.Builder source)
		{
			return default(T);
		}

		[IteratorStateMachine(typeof(_003COrderBy_003Ed__3<>))]
		public static IEnumerable<T> OrderBy<T>(this List<T> source, Comparison<T> comparison)
		{
			return null;
		}
	}
}
