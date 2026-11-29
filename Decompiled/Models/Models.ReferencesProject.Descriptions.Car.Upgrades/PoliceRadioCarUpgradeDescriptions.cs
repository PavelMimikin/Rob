using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class PoliceRadioCarUpgradeDescriptions
{
	private static readonly Enum<PoliceRadioCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<PoliceRadioCarUpgradeDescription> Enum => null;

	public static PoliceRadioCarUpgradeDescription PoliceRadio1 { get; }

	private static PoliceRadioCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
