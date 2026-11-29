using System;
using Framework.Replication.Enum;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterSlotDescriptions
{
	private static readonly Enum<HelicopterSlotDescription> _enum;

	public static ReadOnlyEnum<HelicopterSlotDescription> Enum => null;

	public static HelicopterSlotDescription RomanovR8 { get; }

	private static HelicopterSlotDescription New(string id, Func<HelicopterDescription> defaultHelicopterFunc, Func<InventoryItemDescription> inventoryItemFunc, HelicopterTrunkDescription trunk)
	{
		return null;
	}
}
