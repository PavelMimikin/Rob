using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DictionaryEnumerator<TKey, TValue> : IDictionaryEnumerator, IEnumerator
	{
		private readonly IEnumerator<KeyValuePair<TKey, TValue>> _inner;

		public DictionaryEntry Entry
		{
			get
			{
				return default(DictionaryEntry);
			}
		}

		public object Key
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public object Value
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public object Current
		{
			get
			{
				return null;
			}
		}

		internal DictionaryEnumerator([Nullable(new byte[] { 1, 0, 1, 1 })] IEnumerator<KeyValuePair<TKey, TValue>> inner)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}
}
