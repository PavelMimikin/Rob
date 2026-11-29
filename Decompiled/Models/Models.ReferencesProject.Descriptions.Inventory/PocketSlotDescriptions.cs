using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class PocketSlotDescriptions
{
	private static readonly Enum<PocketSlotDescription> _enum;

	public static ReadOnlyEnum<PocketSlotDescription> Enum => null;

	public static PocketSlotDescription Slot0 { get; }

	public static PocketSlotDescription Slot1 { get; }

	public static PocketSlotDescription Slot2 { get; }

	public static PocketSlotDescription Slot3 { get; }

	private static PocketSlotDescription New(string id)
	{
		return null;
	}
}
