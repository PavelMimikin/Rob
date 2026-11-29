using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Collection;

public class CollectionItemSlotDescription : EnumItem
{
	private static readonly Enum<CollectionItemSlotDescription> _enum;

	public static ReadOnlyEnum<CollectionItemSlotDescription> Enum => null;

	public static CollectionItemSlotDescription Slot0 { get; }

	public static CollectionItemSlotDescription Slot1 { get; }

	public static CollectionItemSlotDescription Slot2 { get; }

	public static CollectionItemSlotDescription Slot3 { get; }

	public static CollectionItemSlotDescription Slot4 { get; }

	public static CollectionItemSlotDescription Slot5 { get; }

	public static CollectionItemSlotDescription Slot6 { get; }

	public static CollectionItemSlotDescription Slot7 { get; }

	public static CollectionItemSlotDescription Slot8 { get; }

	public static CollectionItemSlotDescription Slot9 { get; }

	private CollectionItemSlotDescription(string id)
		: base(null, 0)
	{
	}
}
