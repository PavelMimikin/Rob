using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.Collections;
using UI;

namespace Game.UI
{
	public class PointerItemsModel<T>
	{
		private readonly Dictionary<T, PointerButtonView> _items;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<T, PointerButtonView> _003CItems_003Ek__BackingField;

		public ReadOnlyDictionaryNonAlloc<T, PointerButtonView> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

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
}
