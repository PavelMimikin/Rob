using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Prison;

public class PrisonEnterTypeDescription : EnumItem
{
	private static readonly Enum<PrisonEnterTypeDescription> _enum;

	public static ReadOnlyEnum<PrisonEnterTypeDescription> Enum => null;

	public int Years { get; }

	public static PrisonEnterTypeDescription BeforeRealmLifetimeEnded { get; }

	public static PrisonEnterTypeDescription AfterRealmLifetimeEnded { get; }

	private PrisonEnterTypeDescription(string id, int years)
		: base(null, 0)
	{
	}
}
