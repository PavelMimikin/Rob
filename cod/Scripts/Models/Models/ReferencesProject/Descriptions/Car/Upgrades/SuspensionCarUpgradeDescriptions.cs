using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class SuspensionCarUpgradeDescriptions
	{
		private static readonly Enum<SuspensionCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly SuspensionCarUpgradeDescription _003CSuspension1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SuspensionCarUpgradeDescription _003CSuspension2_003Ek__BackingField;

		public static ReadOnlyEnum<SuspensionCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SuspensionCarUpgradeDescription Suspension1
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension1_003Ek__BackingField;
			}
		}

		public static SuspensionCarUpgradeDescription Suspension2
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension2_003Ek__BackingField;
			}
		}

		private static SuspensionCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
