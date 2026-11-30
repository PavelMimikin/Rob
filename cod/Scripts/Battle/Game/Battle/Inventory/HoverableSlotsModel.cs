using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.Collections;
using UI;

namespace Game.Battle.Inventory
{
	public class HoverableSlotsModel
	{
		private readonly Dictionary<IItemMoveContext, PointerButtonView> _items;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<IItemMoveContext, PointerButtonView> _003CItems_003Ek__BackingField;

		public ReadOnlyDictionaryNonAlloc<IItemMoveContext, PointerButtonView> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public void Add(IItemMoveContext model, PointerButtonView view)
		{
		}

		public void Remove(IItemMoveContext model)
		{
		}
	}
}
