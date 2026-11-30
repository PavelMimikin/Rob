using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchDescriptions
	{
		private static readonly Enum<CargoOpenWorkbenchDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchDescription _003CWorkbench2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchDescription _003CLabTable1_003Ek__BackingField;

		public static ReadOnlyEnum<CargoOpenWorkbenchDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoOpenWorkbenchDescription Workbench2
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbench2_003Ek__BackingField;
			}
		}

		public static CargoOpenWorkbenchDescription LabTable1
		{
			[CompilerGenerated]
			get
			{
				return _003CLabTable1_003Ek__BackingField;
			}
		}

		private static CargoOpenWorkbenchDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, int slotsCount, CargoOpenWorkbenchContext context, CargoWorkbenchTypeDescription workbenchType, IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> additionalSlotUpgrades, IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> availableSpeedupUpgradeSlots)
		{
			return null;
		}

		private static CargoOpenWorkbenchContext CreateLabTable1Context()
		{
			return null;
		}

		private static CargoOpenWorkbenchContext CreateWorkbench2Context()
		{
			return null;
		}
	}
}
