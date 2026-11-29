using Framework.Replication.Enum;
using Models.References.DamageZone;

namespace Models.ReferencesProject.Descriptions.DamageZone;

public static class DamageZoneEffectDescriptions
{
	private static readonly Enum<DamageZoneEffectDescription> _enum;

	public static ReadOnlyEnum<DamageZoneEffectDescription> Enum => null;

	public static DamageZoneEffectDescription Default { get; }

	private static DamageZoneEffectDescription New(string id, int damage, long damagePeriod, float velocityModifier, bool isBlockSprint, bool isBlockJump)
	{
		return null;
	}
}
