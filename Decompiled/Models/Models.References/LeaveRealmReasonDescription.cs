using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Prison;

namespace Models.References;

public class LeaveRealmReasonDescription : EnumItem
{
	private static readonly Enum<LeaveRealmReasonDescription> _enum;

	public static ReadOnlyEnum<LeaveRealmReasonDescription> Enum => null;

	public PrisonEnterTypeDescription PrisonEnterType { get; }

	public bool IsBeforeRealmLifetimeEnded { get; }

	public static LeaveRealmReasonDescription BeforeRealmLifetimeEnded { get; }

	public static LeaveRealmReasonDescription AfterRealmLifetimeEnded { get; }

	private LeaveRealmReasonDescription(string id, PrisonEnterTypeDescription prisonEnterType, bool isBeforeRealmLifetimeEnded)
		: base(null, 0)
	{
	}
}
