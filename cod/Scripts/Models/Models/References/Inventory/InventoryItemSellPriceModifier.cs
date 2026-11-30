using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class InventoryItemSellPriceModifier : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CModifier_003Ek__BackingField;

		public float Modifier
		{
			[CompilerGenerated]
			get
			{
				return _003CModifier_003Ek__BackingField;
			}
		}

		public InventoryItemSellPriceModifier(string id, int index, float modifier)
			: base(null, 0)
		{
		}

		public int GetSellPrice(int basePrice)
		{
			return 0;
		}
	}
}
