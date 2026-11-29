using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.List;

public class ListData<T> : IListData<T>, IData, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IListDataProvider<T> where T : notnull, IData
{
	[CompilerGenerated]
	private ListDataProviderAddedHandler<T>? m_Added;

	[CompilerGenerated]
	private ListDataProviderRemovedHandler? m_Removed;

	[CompilerGenerated]
	private ListDataProviderClearedHandler? m_Cleared;

	private readonly int _capacity;

	private readonly Func<T> _build;

	private readonly List<T> _collection;

	int IListDataProvider<T>.Capacity => 0;

	public int Count => 0;

	public T this[int index] => default;

	private event ListDataProviderAddedHandler<T>? Added
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event ListDataProviderAddedHandler<T> IListDataProvider<T>.Added
	{
		add
		{
		}
		remove
		{
		}
	}

	private event ListDataProviderRemovedHandler? Removed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event ListDataProviderRemovedHandler IListDataProvider<T>.Removed
	{
		add
		{
		}
		remove
		{
		}
	}

	private event ListDataProviderClearedHandler? Cleared
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event ListDataProviderClearedHandler IListDataProvider<T>.Cleared
	{
		add
		{
		}
		remove
		{
		}
	}

	public ListData(int capacity, Func<T> build)
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public T Add()
	{
		return default;
	}

	public void RemoveLast()
	{
	}

	void IListDataProvider<T>.RemoveLast(int count)
	{
	}

	public void Clear()
	{
	}

	public TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) where TIn : notnull where TOut : notnull
	{
		return default;
	}

	public void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg) where TIn : notnull
	{
	}

	public TOut Visit<TOut>(IOutDataVisitor<TOut> visitor) where TOut : notnull
	{
		return default;
	}

	public List<T>.Enumerator GetEnumerator()
	{
		return default;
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
