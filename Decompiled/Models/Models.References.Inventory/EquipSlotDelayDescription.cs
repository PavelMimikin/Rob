using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory;

public class EquipSlotDelayDescription : EnumItem
{
	public static readonly long NoDelayValue;

	private static readonly Enum<EquipSlotDelayDescription> _enum;

	public static ReadOnlyEnum<EquipSlotDelayDescription> Enum => null;

	public long DelayTime { get; }

	public static EquipSlotDelayDescription PrimaryWeapon { get; }

	public static EquipSlotDelayDescription SecondaryWeapon { get; }

	public static EquipSlotDelayDescription Vest { get; }

	private EquipSlotDelayDescription(string id, long delayTime)
		: base(null, 0)
	{
	}
}
