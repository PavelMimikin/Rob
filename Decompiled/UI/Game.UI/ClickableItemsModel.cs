using System.Collections.Generic;
using Framework.Core.Collections;
using UI;

namespace Game.UI;

public class ClickableItemsModel<T> : IClickableItemsModel
{
	private readonly Dictionary<T, CompositeButtonView> _items;

	public ReadOnly.Dictionary<T, CompositeButtonView> Items { get; }

	public IReadOnlyCollection<CompositeButtonView> Values => null;

	public void Add(T model, CompositeButtonView view)
	{
	}

	public bool Remove(T model)
	{
		return false;
	}

	public void Clear()
	{
	}
}
