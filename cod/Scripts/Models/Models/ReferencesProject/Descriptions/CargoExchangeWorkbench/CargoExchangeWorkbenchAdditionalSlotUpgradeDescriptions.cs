using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoExchangeWorkbench;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench
{
	public static class CargoExchangeWorkbenchAdditionalSlotUpgradeDescriptions
	{
		private static readonly Enum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoExchangeWorkbenchAdditionalSlotUpgradeDescription _003CAdditionalSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoExchangeWorkbenchAdditionalSlotUpgradeDescription _003CAdditionalSlot2_003Ek__BackingField;

		public static ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot1
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlot1_003Ek__BackingField;
			}
		}

		public static CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot2
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlot2_003Ek__BackingField;
			}
		}

		private static CargoExchangeWorkbenchAdditionalSlotUpgradeDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, int additionalSlots)
		{
			return null;
		}
	}
}
