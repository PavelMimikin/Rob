using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class SteeringRackCarUpgradeDescriptions
{
	private static readonly Enum<SteeringRackCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<SteeringRackCarUpgradeDescription> Enum => null;

	public static SteeringRackCarUpgradeDescription SteeringRack1 { get; }

	public static SteeringRackCarUpgradeDescription SteeringRack2 { get; }

	private static SteeringRackCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
