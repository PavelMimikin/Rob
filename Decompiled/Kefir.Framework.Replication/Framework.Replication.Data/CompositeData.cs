using System.Collections.Generic;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data;

public class CompositeData : IData, ICompositeDataProvider<IData>
{
	private readonly List<string> _keys;

	private readonly List<IData> _items;

	int ICompositeDataProvider<IData>.Count => 0;

	IData ICompositeDataProvider<IData>.this[int index] => null;

	protected CompositeData()
	{
	}

	protected T Add<T>(string key, T data) where T : notnull, IData
	{
		return default;
	}

	string ICompositeDataProvider<IData>.GetKey(int index)
	{
		return null;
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
}
