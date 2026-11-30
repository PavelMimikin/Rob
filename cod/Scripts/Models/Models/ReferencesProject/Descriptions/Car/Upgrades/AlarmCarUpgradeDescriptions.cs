using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class AlarmCarUpgradeDescriptions
	{
		private static readonly Enum<AlarmCarUpgradeDescription> _enum;

		public static ReadOnlyEnum<AlarmCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private static AlarmCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
