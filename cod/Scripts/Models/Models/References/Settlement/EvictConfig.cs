using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Settlement
{
	[BinarySerializable]
	public class EvictConfig
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CPriceItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCastTime_003Ek__BackingField;

		public Func<InventoryItemDescription> PriceItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPriceItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription PriceItem
		{
			get
			{
				return null;
			}
		}

		public long CastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCastTime_003Ek__BackingField;
			}
		}

		public EvictConfig(Func<InventoryItemDescription> priceItemFunc, long castTime)
		{
		}
	}
}
