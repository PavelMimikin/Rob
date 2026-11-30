using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchSpeedupUpgradeDescriptions
	{
		private static readonly Enum<CargoOpenWorkbenchSpeedupUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchSpeedupUpgradeDescription _003CToolbox1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchSpeedupUpgradeDescription _003CCircularSaw1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchSpeedupUpgradeDescription _003CPlasmaCutter1_003Ek__BackingField;

		public static ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoOpenWorkbenchSpeedupUpgradeDescription Toolbox1
		{
			[CompilerGenerated]
			get
			{
				return _003CToolbox1_003Ek__BackingField;
			}
		}

		public static CargoOpenWorkbenchSpeedupUpgradeDescription CircularSaw1
		{
			[CompilerGenerated]
			get
			{
				return _003CCircularSaw1_003Ek__BackingField;
			}
		}

		public static CargoOpenWorkbenchSpeedupUpgradeDescription PlasmaCutter1
		{
			[CompilerGenerated]
			get
			{
				return _003CPlasmaCutter1_003Ek__BackingField;
			}
		}

		private static CargoOpenWorkbenchSpeedupUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription slotType, float speedupPercent)
		{
			return null;
		}
	}
}
