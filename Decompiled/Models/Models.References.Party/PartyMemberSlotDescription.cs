using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Party;

public class PartyMemberSlotDescription : EnumItem
{
	private static readonly Enum<PartyMemberSlotDescription> _enum;

	public static ReadOnlyEnum<PartyMemberSlotDescription> Enum => null;

	public static PartyMemberSlotDescription Slot0 { get; }

	public static PartyMemberSlotDescription Slot1 { get; }

	public static PartyMemberSlotDescription Slot2 { get; }

	private PartyMemberSlotDescription(string id)
		: base(null, 0)
	{
	}
}
