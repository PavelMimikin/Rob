using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Text.Json.Serialization;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DebuggerTypeProxy(typeof(ConfigurationList<>.ConfigurationListDebugView))]
internal abstract class ConfigurationList<TItem> : IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable
{
	private sealed class ConfigurationListDebugView
	{
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TItem[] Items => null;

		public ConfigurationListDebugView(ConfigurationList<TItem> collection)
		{
		}
	}

	protected readonly List<TItem> _list;

	public abstract bool IsReadOnly { get; }

	public TItem this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int Count => 0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string DebuggerDisplay => null;

	public ConfigurationList(IEnumerable<TItem> source = null)
	{
	}

	protected abstract void OnCollectionModifying();

	protected virtual void ValidateAddedValue(TItem item)
	{
	}

	public void Add(TItem item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(TItem item)
	{
		return false;
	}

	public void CopyTo(TItem[] array, int arrayIndex)
	{
	}

	public List<TItem>.Enumerator GetEnumerator()
	{
		return default;
	}

	public int IndexOf(TItem item)
	{
		return 0;
	}

	public void Insert(int index, TItem item)
	{
	}

	public bool Remove(TItem item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
