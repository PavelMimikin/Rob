using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.MoneyWorkbench;

namespace Models.ReferencesProject.Descriptions.Plot
{
	public static class MoneyWorkbenchSpeedupUpgradeDescriptions
	{
		private static readonly Enum<MoneyWorkbenchSpeedupUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly MoneyWorkbenchSpeedupUpgradeDescription _003CSpeedup0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MoneyWorkbenchSpeedupUpgradeDescription _003CSpeedup1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MoneyWorkbenchSpeedupUpgradeDescription _003CSpeedup2_003Ek__BackingField;

		public static ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static MoneyWorkbenchSpeedupUpgradeDescription Speedup0
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup0_003Ek__BackingField;
			}
		}

		public static MoneyWorkbenchSpeedupUpgradeDescription Speedup1
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup1_003Ek__BackingField;
			}
		}

		public static MoneyWorkbenchSpeedupUpgradeDescription Speedup2
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup2_003Ek__BackingField;
			}
		}

		private static MoneyWorkbenchSpeedupUpgradeDescription New(string id, float dirtyCashPerPeriodModifier, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
