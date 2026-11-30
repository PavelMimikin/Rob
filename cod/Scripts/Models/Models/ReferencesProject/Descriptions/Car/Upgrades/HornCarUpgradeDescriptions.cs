using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class HornCarUpgradeDescriptions
	{
		private static readonly Enum<HornCarUpgradeDescription> _enum;

		public static ReadOnlyEnum<HornCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private static HornCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
