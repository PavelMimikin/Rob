using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character;

public class DeathReasonDescription : EnumItem
{
	private static readonly Enum<DeathReasonDescription> _enum;

	public static ReadOnlyEnum<DeathReasonDescription> Enum => null;

	public static DeathReasonDescription PlayerDamage { get; }

	public static DeathReasonDescription FallDamage { get; }

	public static DeathReasonDescription VelocityDamage { get; }

	public static DeathReasonDescription Drowned { get; }

	public static DeathReasonDescription UnderLocation { get; }

	public static DeathReasonDescription Suicide { get; }

	public static DeathReasonDescription DamageZone { get; }

	private DeathReasonDescription(string id)
		: base(null, 0)
	{
	}
}
