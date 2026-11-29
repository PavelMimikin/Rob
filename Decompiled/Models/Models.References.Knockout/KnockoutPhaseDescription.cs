using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Knockout;

public class KnockoutPhaseDescription : EnumItem
{
	private static readonly Enum<KnockoutPhaseDescription> _enum;

	public static ReadOnlyEnum<KnockoutPhaseDescription> Enum => null;

	public static KnockoutPhaseDescription KnockedOut { get; }

	public static KnockoutPhaseDescription DelayAfterRevive { get; }

	private KnockoutPhaseDescription(string id)
		: base(null, 0)
	{
	}
}
