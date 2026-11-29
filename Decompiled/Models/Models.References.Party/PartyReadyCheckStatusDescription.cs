using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Party;

public class PartyReadyCheckStatusDescription : EnumItem
{
	private static readonly Enum<PartyReadyCheckStatusDescription> _enum;

	public static ReadOnlyEnum<PartyReadyCheckStatusDescription> Enum => null;

	public static PartyReadyCheckStatusDescription Ready { get; }

	public static PartyReadyCheckStatusDescription NotReady { get; }

	private PartyReadyCheckStatusDescription(string id)
		: base(null, 0)
	{
	}
}
