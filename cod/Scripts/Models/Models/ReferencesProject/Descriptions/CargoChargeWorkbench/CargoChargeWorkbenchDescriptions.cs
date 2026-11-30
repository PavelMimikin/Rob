using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench
{
	public static class CargoChargeWorkbenchDescriptions
	{
		private static readonly Enum<CargoChargeWorkbenchDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoChargeWorkbenchDescription _003CGardenBed_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoChargeWorkbenchDescription _003CLabFreezer1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoChargeWorkbenchDescription _003CLabFreezer2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoChargeWorkbenchDescription _003CLabFreezer3_003Ek__BackingField;

		public static ReadOnlyEnum<CargoChargeWorkbenchDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoChargeWorkbenchDescription GardenBed
		{
			[CompilerGenerated]
			get
			{
				return _003CGardenBed_003Ek__BackingField;
			}
		}

		public static CargoChargeWorkbenchDescription LabFreezer1
		{
			[CompilerGenerated]
			get
			{
				return _003CLabFreezer1_003Ek__BackingField;
			}
		}

		public static CargoChargeWorkbenchDescription LabFreezer2
		{
			[CompilerGenerated]
			get
			{
				return _003CLabFreezer2_003Ek__BackingField;
			}
		}

		public static CargoChargeWorkbenchDescription LabFreezer3
		{
			[CompilerGenerated]
			get
			{
				return _003CLabFreezer3_003Ek__BackingField;
			}
		}

		private static CargoChargeWorkbenchDescription New(string id, CargoChargeWorkbenchTypeDescription workbenchType, Func<InventoryItemDescription> inventoryItemFunc, int cargoInventorySlotsCount, long tickPeriod, bool canCollectChargedCargoReward, long collectChargedCargoRewardTime, CargoChargeWorkbenchContext context, IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> speedupUpgradeSlots)
		{
			return null;
		}

		private static CargoChargeWorkbenchContext CreateGardenBedContext()
		{
			return null;
		}

		private static CargoChargeWorkbenchContext CreateLabFreezer1Context()
		{
			return null;
		}

		private static CargoChargeWorkbenchContext CreateLabFreezer2Context()
		{
			return null;
		}

		private static CargoChargeWorkbenchContext CreateLabFreezer3Context()
		{
			return null;
		}
	}
}
