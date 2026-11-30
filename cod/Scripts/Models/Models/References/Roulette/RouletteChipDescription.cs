using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette
{
	[BinarySerializable]
	public class RouletteChipDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CDenomination_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public int Denomination
		{
			[CompilerGenerated]
			get
			{
				return _003CDenomination_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public RouletteChipDescription(string id, int index, int denomination, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}
	}
}
