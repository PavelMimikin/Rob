using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class EngineCoolingCarUpgradeDescriptions
	{
		private static readonly Enum<EngineCoolingCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly EngineCoolingCarUpgradeDescription _003CEngineCooling1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EngineCoolingCarUpgradeDescription _003CEngineCooling2_003Ek__BackingField;

		public static ReadOnlyEnum<EngineCoolingCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static EngineCoolingCarUpgradeDescription EngineCooling1
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCooling1_003Ek__BackingField;
			}
		}

		public static EngineCoolingCarUpgradeDescription EngineCooling2
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCooling2_003Ek__BackingField;
			}
		}

		private static EngineCoolingCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
