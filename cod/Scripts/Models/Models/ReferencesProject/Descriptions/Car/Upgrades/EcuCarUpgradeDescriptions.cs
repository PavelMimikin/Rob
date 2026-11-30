using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class EcuCarUpgradeDescriptions
	{
		private static readonly Enum<EcuCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly EcuCarUpgradeDescription _003CEcu1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EcuCarUpgradeDescription _003CEcu2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EcuCarUpgradeDescription _003CEcu3_003Ek__BackingField;

		public static ReadOnlyEnum<EcuCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static EcuCarUpgradeDescription Ecu1
		{
			[CompilerGenerated]
			get
			{
				return _003CEcu1_003Ek__BackingField;
			}
		}

		public static EcuCarUpgradeDescription Ecu2
		{
			[CompilerGenerated]
			get
			{
				return _003CEcu2_003Ek__BackingField;
			}
		}

		public static EcuCarUpgradeDescription Ecu3
		{
			[CompilerGenerated]
			get
			{
				return _003CEcu3_003Ek__BackingField;
			}
		}

		private static EcuCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
