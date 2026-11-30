using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Safe
{
	[BinarySerializable]
	public class UnlockSafeDoorConfig
	{
		[CompilerGenerated]
		private readonly int _003CRequiredPlayersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSetDrillTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRemoveDrillTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRemoveDrillCoinsReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CDrillItemFunc_003Ek__BackingField;

		public int RequiredPlayersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredPlayersCount_003Ek__BackingField;
			}
		}

		public long SetDrillTime
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrillTime_003Ek__BackingField;
			}
		}

		public long RemoveDrillTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrillTime_003Ek__BackingField;
			}
		}

		public int RemoveDrillCoinsReward
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveDrillCoinsReward_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> DrillItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription DrillItem
		{
			get
			{
				return null;
			}
		}

		public UnlockSafeDoorConfig(int requiredPlayersCount, long setDrillTime, long removeDrillTime, int removeDrillCoinsReward, Func<InventoryItemDescription> drillItemFunc)
		{
		}
	}
}
