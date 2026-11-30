using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;

namespace Framework.Replication.Enum
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ReadOnlyEnum<T> : IEnum<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable where T : class, IEnumItem
	{
		private readonly List<T> _items;

		private readonly Dictionary<string, T> _idsCache;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public Dictionary<string, T>.KeyCollection Keys
		{
			get
			{
				return null;
			}
		}

		IEnumerable<string> IEnum<T>.Keys
		{
			get
			{
				return null;
			}
		}

		public T this[int index]
		{
			get
			{
				return null;
			}
		}

		public T this[string key]
		{
			get
			{
				return null;
			}
		}

		protected void AddItem(T item)
		{
		}

		public bool TryFromIndex(int index, [MaybeNullWhen(false)] out T item)
		{
			item = null;
			return false;
		}

		public bool TryFromId(string id, [MaybeNullWhen(false)] out T item)
		{
			item = null;
			return false;
		}

		public List<T>.Enumerator GetEnumerator()
		{
			return default(List<T>.Enumerator);
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
