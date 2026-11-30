using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class InventoryItemsPriceDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly InventoryItemsPrice _003CItemsPrice_003Ek__BackingField;

		public InventoryItemsPrice ItemsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CItemsPrice_003Ek__BackingField;
			}
		}

		public InventoryItemsPriceDescription(string id, int index, InventoryItemsPrice itemsPrice)
			: base(null, 0)
		{
		}
	}
}
