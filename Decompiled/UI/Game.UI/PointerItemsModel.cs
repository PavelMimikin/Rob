using System.Collections.Generic;
using Models.Utils.Collections;
using UI;

namespace Game.UI;

public class PointerItemsModel<T>
{
	private readonly Dictionary<T, PointerButtonView> _items;

	public ReadOnlyDictionaryNonAlloc<T, PointerButtonView> Items { get; }

	public void Add(T model, PointerButtonView view)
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
