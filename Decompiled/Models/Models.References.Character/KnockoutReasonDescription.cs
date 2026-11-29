using Framework.Core.Identified;

namespace Models.References.Character;

public class KnockoutReasonDescription : Identified
{
	public static KnockoutReasonDescription PlayerDamage { get; }

	public static KnockoutReasonDescription FallDamage { get; }

	public static KnockoutReasonDescription VelocityDamage { get; }

	public static KnockoutReasonDescription StaminaDamage { get; }

	public static KnockoutReasonDescription DamageZone { get; }

	private KnockoutReasonDescription(string id)
		: base(null)
	{
	}
}
