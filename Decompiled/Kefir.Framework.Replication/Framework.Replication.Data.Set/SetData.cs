using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data.Set;

public class SetData<T> : ISetData<T>, IData, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISetDataProvider<T> where T : notnull
{
	[CompilerGenerated]
	private SetDataProviderAddedHandler<T>? m_Added;

	[CompilerGenerated]
	private SetDataProviderRemovedHandler<T>? m_Removed;

	[CompilerGenerated]
	private SetDataProviderClearingHandler? m_Clearing;

	private readonly int _capacity;

	private readonly IPrimitiveSerializer<T> _serializer;

	private readonly HashSet<T> _items;

	int ISetDataProvider<T>.Capacity => 0;

	IPrimitiveSerializer<T> ISetDataProvider<T>.Serializer => null;

	public int Count => 0;

	private event SetDataProviderAddedHandler<T>? Added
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

	event SetDataProviderAddedHandler<T> ISetDataProvider<T>.Added
	{
		add
		{
		}
		remove
		{
		}
	}

	private event SetDataProviderRemovedHandler<T>? Removed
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

	event SetDataProviderRemovedHandler<T> ISetDataProvider<T>.Removed
	{
		add
		{
		}
		remove
		{
		}
	}

	private event SetDataProviderClearingHandler? Clearing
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

	event SetDataProviderClearingHandler ISetDataProvider<T>.Clearing
	{
		add
		{
		}
		remove
		{
		}
	}

	public SetData(int capacity, IPrimitiveSerializer<T> serializer)
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public bool Add(T item)
	{
		return false;
	}

	public bool Remove(T item)
	{
		return false;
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

	public HashSet<T>.Enumerator GetEnumerator()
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
