using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class EcuCarUpgradeDescriptions
{
	private static readonly Enum<EcuCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<EcuCarUpgradeDescription> Enum => null;

	public static EcuCarUpgradeDescription Ecu1 { get; }

	public static EcuCarUpgradeDescription Ecu2 { get; }

	public static EcuCarUpgradeDescription Ecu3 { get; }

	private static EcuCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
