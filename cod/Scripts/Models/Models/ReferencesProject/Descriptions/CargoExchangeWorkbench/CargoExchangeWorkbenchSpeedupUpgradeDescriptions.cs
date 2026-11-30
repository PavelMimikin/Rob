using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoExchangeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench
{
	public static class CargoExchangeWorkbenchSpeedupUpgradeDescriptions
	{
		private static readonly Enum<CargoExchangeWorkbenchSpeedupUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoExchangeWorkbenchSpeedupUpgradeDescription _003CSpeedup1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoExchangeWorkbenchSpeedupUpgradeDescription _003CSpeedup2_003Ek__BackingField;

		public static ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoExchangeWorkbenchSpeedupUpgradeDescription Speedup1
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup1_003Ek__BackingField;
			}
		}

		public static CargoExchangeWorkbenchSpeedupUpgradeDescription Speedup2
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup2_003Ek__BackingField;
			}
		}

		private static CargoExchangeWorkbenchSpeedupUpgradeDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, float speedupPercent)
		{
			return null;
		}
	}
}
