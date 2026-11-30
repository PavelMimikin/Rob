using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class NitroCarUpgradeDescriptions
	{
		private static readonly Enum<NitroCarUpgradeDescription> _enum;

		public static ReadOnlyEnum<NitroCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private static NitroCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
