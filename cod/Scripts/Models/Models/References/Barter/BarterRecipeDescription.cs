using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Barter
{
	[BinarySerializable]
	public class BarterRecipeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<InventoryItemDescription, int>> _003CLazyItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CResultItemFunc_003Ek__BackingField;

		public Lazy<IReadOnlyDictionary<InventoryItemDescription, int>> LazyItems
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyItems_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<InventoryItemDescription, int> Items
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> ResultItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CResultItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription ResultItem
		{
			get
			{
				return null;
			}
		}

		public BarterRecipeDescription(string id, int index, Lazy<IReadOnlyDictionary<InventoryItemDescription, int>> lazyItems, Func<InventoryItemDescription> resultItemFunc)
			: base(null, 0)
		{
		}
	}
}
