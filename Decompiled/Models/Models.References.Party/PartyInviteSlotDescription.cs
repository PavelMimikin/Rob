using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Party;

public class PartyInviteSlotDescription : EnumItem
{
	private static readonly Enum<PartyInviteSlotDescription> _enum;

	public static ReadOnlyEnum<PartyInviteSlotDescription> Enum => null;

	public static PartyInviteSlotDescription Slot0 { get; }

	public static PartyInviteSlotDescription Slot1 { get; }

	private PartyInviteSlotDescription(string id)
		: base(null, 0)
	{
	}
}
