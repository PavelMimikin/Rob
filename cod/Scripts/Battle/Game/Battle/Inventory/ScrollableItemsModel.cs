using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.UI;

namespace Game.Battle.Inventory
{
	public class ScrollableItemsModel
	{
		[TupleElementNames(new string[] { "scroll", "scrollSector" })]
		private readonly Dictionary<IItemMoveContext, ValueTuple<ScrollRect, float>> _items;

		public void Add(IItemMoveContext model, ScrollRect scroll, float scrollSector)
		{
		}

		public void Remove(IItemMoveContext model)
		{
		}

		public bool TryGetValue(IItemMoveContext model, [TupleElementNames(new string[] { "scroll", "scrollSector" })] out ValueTuple<ScrollRect, float> item)
		{
			item = default(ValueTuple<ScrollRect, float>);
			return false;
		}
	}
}
