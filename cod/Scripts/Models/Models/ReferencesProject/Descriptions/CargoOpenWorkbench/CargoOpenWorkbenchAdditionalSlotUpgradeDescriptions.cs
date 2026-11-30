using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchAdditionalSlotUpgradeDescriptions
	{
		private static readonly Enum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchAdditionalSlotUpgradeDescription _003CClamp_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoOpenWorkbenchAdditionalSlotUpgradeDescription _003CWeigher_003Ek__BackingField;

		public static ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoOpenWorkbenchAdditionalSlotUpgradeDescription Clamp
		{
			[CompilerGenerated]
			get
			{
				return _003CClamp_003Ek__BackingField;
			}
		}

		public static CargoOpenWorkbenchAdditionalSlotUpgradeDescription Weigher
		{
			[CompilerGenerated]
			get
			{
				return _003CWeigher_003Ek__BackingField;
			}
		}

		private static CargoOpenWorkbenchAdditionalSlotUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
