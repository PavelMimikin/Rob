using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class InventoryItemsPrice
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<InventoryItemWithAmount> _003CItems_003Ek__BackingField;

		public IReadOnlyList<InventoryItemWithAmount> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public InventoryItemsPrice(IReadOnlyList<InventoryItemWithAmount> items)
		{
		}
	}
}
