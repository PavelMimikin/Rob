using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class SteeringRackCarUpgradeDescriptions
	{
		private static readonly Enum<SteeringRackCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly SteeringRackCarUpgradeDescription _003CSteeringRack1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SteeringRackCarUpgradeDescription _003CSteeringRack2_003Ek__BackingField;

		public static ReadOnlyEnum<SteeringRackCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SteeringRackCarUpgradeDescription SteeringRack1
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRack1_003Ek__BackingField;
			}
		}

		public static SteeringRackCarUpgradeDescription SteeringRack2
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRack2_003Ek__BackingField;
			}
		}

		private static SteeringRackCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
