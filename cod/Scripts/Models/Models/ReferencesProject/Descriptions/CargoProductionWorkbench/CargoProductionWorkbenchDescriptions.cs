using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoProductionWorkbench
{
	public static class CargoProductionWorkbenchDescriptions
	{
		private static readonly Enum<CargoProductionWorkbenchDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoProductionWorkbenchDescription _003CWorkbench1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoProductionWorkbenchDescription _003CWorkbench2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoProductionWorkbenchDescription _003CWorkbench3_003Ek__BackingField;

		public static ReadOnlyEnum<CargoProductionWorkbenchDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoProductionWorkbenchDescription Workbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbench1_003Ek__BackingField;
			}
		}

		public static CargoProductionWorkbenchDescription Workbench2
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbench2_003Ek__BackingField;
			}
		}

		public static CargoProductionWorkbenchDescription Workbench3
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbench3_003Ek__BackingField;
			}
		}

		private static CargoProductionWorkbenchDescription New(string id, CargoProductionWorkbenchContext context, Func<InventoryItemDescription> inventoryItemFunc, long resultTickDuration, int resultTickCount, IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> availableResultWeightsUpgradeSlots)
		{
			return null;
		}

		private static CargoProductionWorkbenchContext CreateWorkbench1Context()
		{
			return null;
		}

		private static CargoProductionWorkbenchContext CreateWorkbench2Context()
		{
			return null;
		}

		private static CargoProductionWorkbenchContext CreateWorkbench3Context()
		{
			return null;
		}
	}
}
