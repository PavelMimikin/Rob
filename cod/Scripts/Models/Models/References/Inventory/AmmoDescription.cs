using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class AmmoDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CBasePrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemSellPriceModifier> _003CSellPriceModifierFunc_003Ek__BackingField;

		public int BasePrice
		{
			[CompilerGenerated]
			get
			{
				return _003CBasePrice_003Ek__BackingField;
			}
		}

		public Func<InventoryItemSellPriceModifier> SellPriceModifierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSellPriceModifierFunc_003Ek__BackingField;
			}
		}

		public InventoryItemSellPriceModifier SellPriceModifier
		{
			get
			{
				return null;
			}
		}

		public int SellPrice
		{
			get
			{
				return 0;
			}
		}

		public AmmoDescription(string id, int index, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc)
			: base(null, 0)
		{
		}
	}
}
