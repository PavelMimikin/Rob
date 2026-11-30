using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class TrunkInventoryCarUpgradeDescriptions
	{
		private static readonly Enum<TrunkInventoryCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly TrunkInventoryCarUpgradeDescription _003CInventory1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TrunkInventoryCarUpgradeDescription _003CInventory2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TrunkInventoryCarUpgradeDescription _003CInventory3_003Ek__BackingField;

		public static ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static int MaxAdditionalLines { get; private set; }

		public static TrunkInventoryCarUpgradeDescription Inventory1
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory1_003Ek__BackingField;
			}
		}

		public static TrunkInventoryCarUpgradeDescription Inventory2
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory2_003Ek__BackingField;
			}
		}

		public static TrunkInventoryCarUpgradeDescription Inventory3
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory3_003Ek__BackingField;
			}
		}

		private static TrunkInventoryCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, int additionalLines)
		{
			return null;
		}
	}
}
