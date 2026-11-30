using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class TrunkCargoInventoryCarUpgradeDescriptions
	{
		private static readonly Enum<TrunkCargoInventoryCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly TrunkCargoInventoryCarUpgradeDescription _003CCargo1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TrunkCargoInventoryCarUpgradeDescription _003CCargo2_003Ek__BackingField;

		public static ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static int MaxAdditionalSlots { get; private set; }

		public static TrunkCargoInventoryCarUpgradeDescription Cargo1
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo1_003Ek__BackingField;
			}
		}

		public static TrunkCargoInventoryCarUpgradeDescription Cargo2
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo2_003Ek__BackingField;
			}
		}

		private static TrunkCargoInventoryCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc, int additionalSlots)
		{
			return null;
		}
	}
}
