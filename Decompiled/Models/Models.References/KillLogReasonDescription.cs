using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class KillLogReasonDescription : EnumItem
{
	private static readonly Enum<KillLogReasonDescription> _enum;

	public static ReadOnlyEnum<KillLogReasonDescription> Enum => null;

	public static KillLogReasonDescription Murdered { get; }

	public static KillLogReasonDescription KnockedOut { get; }

	public static KillLogReasonDescription Handcuffed { get; }

	public static KillLogReasonDescription Arrested { get; }

	public static KillLogReasonDescription KnockoutFinish { get; }

	private KillLogReasonDescription(string id)
		: base(null, 0)
	{
	}
}
