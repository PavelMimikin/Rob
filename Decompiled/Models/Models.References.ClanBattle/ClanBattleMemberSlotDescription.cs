using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle;

public class ClanBattleMemberSlotDescription : EnumItem
{
	private static readonly Enum<ClanBattleMemberSlotDescription> _enum;

	public static ReadOnlyEnum<ClanBattleMemberSlotDescription> Enum => null;

	public static ClanBattleMemberSlotDescription Slot0 { get; }

	public static ClanBattleMemberSlotDescription Slot1 { get; }

	public static ClanBattleMemberSlotDescription Slot2 { get; }

	public static ClanBattleMemberSlotDescription Slot3 { get; }

	public static ClanBattleMemberSlotDescription Slot4 { get; }

	public static ClanBattleMemberSlotDescription Slot5 { get; }

	public static ClanBattleMemberSlotDescription Slot6 { get; }

	public static ClanBattleMemberSlotDescription Slot7 { get; }

	public static ClanBattleMemberSlotDescription Slot8 { get; }

	public static ClanBattleMemberSlotDescription Slot9 { get; }

	public static ClanBattleMemberSlotDescription Slot10 { get; }

	public static ClanBattleMemberSlotDescription Slot11 { get; }

	private ClanBattleMemberSlotDescription(string id)
		: base(null, 0)
	{
	}
}
