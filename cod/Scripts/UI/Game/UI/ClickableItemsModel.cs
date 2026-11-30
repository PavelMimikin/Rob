using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using UI;

namespace Game.UI
{
	public class ClickableItemsModel<T> : IClickableItemsModel
	{
		private readonly Dictionary<T, CompositeButtonView> _items;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<T, CompositeButtonView> _003CItems_003Ek__BackingField;

		public ReadOnly.Dictionary<T, CompositeButtonView> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public IReadOnlyCollection<CompositeButtonView> Values
		{
			get
			{
				return null;
			}
		}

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
}
