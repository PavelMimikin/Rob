using System;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class EngineCoolingCarUpgradeDescriptions
{
	private static readonly Enum<EngineCoolingCarUpgradeDescription> _enum;

	public static ReadOnlyEnum<EngineCoolingCarUpgradeDescription> Enum => null;

	public static EngineCoolingCarUpgradeDescription EngineCooling1 { get; }

	public static EngineCoolingCarUpgradeDescription EngineCooling2 { get; }

	private static EngineCoolingCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
