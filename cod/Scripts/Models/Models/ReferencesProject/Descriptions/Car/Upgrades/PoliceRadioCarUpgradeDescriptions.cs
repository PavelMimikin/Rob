using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class PoliceRadioCarUpgradeDescriptions
	{
		private static readonly Enum<PoliceRadioCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly PoliceRadioCarUpgradeDescription _003CPoliceRadio1_003Ek__BackingField;

		public static ReadOnlyEnum<PoliceRadioCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PoliceRadioCarUpgradeDescription PoliceRadio1
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadio1_003Ek__BackingField;
			}
		}

		private static PoliceRadioCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
