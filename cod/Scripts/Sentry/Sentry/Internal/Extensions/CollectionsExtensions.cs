using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class CollectionsExtensions
	{
		[CompilerGenerated]
		private sealed class _003CWhereNotNullValue_003Ed__4<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(new byte[] { 0, 1, 0 })]
			private KeyValuePair<TKey, TValue> _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(new byte[] { 0, 0, 1, 2 })]
			private IEnumerable<KeyValuePair<TKey, TValue>> source;

			[Nullable(new byte[] { 0, 0, 1, 2 })]
			public IEnumerable<KeyValuePair<TKey, TValue>> _003C_003E3__source;

			[Nullable(new byte[] { 0, 0, 1, 2 })]
			private IEnumerator<KeyValuePair<TKey, TValue>> _003C_003E7__wrap1;

			KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<TKey, TValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<TKey, TValue>);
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
			public _003CWhereNotNullValue_003Ed__4(int _003C_003E1__state)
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
			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public static TValue GetOrCreate<TValue>(this ConcurrentDictionary<string, object> dictionary, string key) where TValue : class, new()
		{
			return null;
		}

		public static TValue TryGetValue<TValue>(this ConcurrentDictionary<string, object> dictionary, string key) where TValue : class
		{
			return null;
		}

		public static void TryCopyTo<TKey, TValue>(this IDictionary<TKey, TValue> from, IDictionary<TKey, TValue> to)
		{
		}

		internal static Dictionary<TKey, TValue> ToDict<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWhereNotNullValue_003Ed__4<, >))]
		public static IEnumerable<KeyValuePair<TKey, TValue>> WhereNotNullValue<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 2 })] this IEnumerable<KeyValuePair<TKey, TValue>> source)
		{
			return null;
		}

		public static IEnumerable<KeyValuePair<TKey, TValue>> Append<TKey, TValue>([Nullable(new byte[] { 1, 0, 1, 1 })] this IEnumerable<KeyValuePair<TKey, TValue>> source, TKey key, TValue value)
		{
			return null;
		}

		public static IReadOnlyList<T> AsReadOnly<T>(this IList<T> list)
		{
			return null;
		}

		public static IReadOnlyDictionary<TKey, TValue> AsReadOnly<TKey, TValue>(this IDictionary<TKey, TValue> dictionary)
		{
			return null;
		}

		public static IEnumerable<T> ExceptNulls<T>([Nullable(new byte[] { 1, 2 })] this IEnumerable<T> source)
		{
			return null;
		}

		public static bool TryGetTypedValue<T>([Nullable(new byte[] { 1, 1, 2 })] this IDictionary<string, object> source, string key, [NotNullWhen(true)] out T value)
		{
			value = default(T);
			return false;
		}
	}
}
