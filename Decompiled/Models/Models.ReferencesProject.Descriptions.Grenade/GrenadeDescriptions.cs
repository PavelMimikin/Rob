using Framework.Replication.Enum;
using Models.References.Damage;
using Models.References.Grenade;
using Models.References.Grenade.GrenadeDamage;

namespace Models.ReferencesProject.Descriptions.Grenade;

public static class GrenadeDescriptions
{
	private static readonly Enum<GrenadeDescription> _enum;

	public static ReadOnlyEnum<GrenadeDescription> Enum => null;

	public static GrenadeDescription FragGrenade { get; }

	public static GrenadeDescription FlashGrenade { get; }

	public static GrenadeDescription SmokeGrenade { get; }

	public static GrenadeDescription GasGrenade { get; }

	private static GrenadeDescription New(string id, long triggerTimer, IGrenadeInstantDamage instantDamage)
	{
		return null;
	}

	private static GrenadeDescription New(string id, long triggerTimer, float specialEffectsRadius, bool instantBlindSpecialEffect)
	{
		return null;
	}

	private static GrenadeDescription New(string id, long triggerTimer, float specialEffectsRadius, int periodsCount, int periodDuration, bool isPeriodSmokeSpecialEffect)
	{
		return null;
	}

	private static GrenadeDescription New(string id, long triggerTimer, IGrenadeInstantDamage instantDamage, float specialEffectsRadius, int periodsCount, int periodDuration, int periodDamageSpecialEffect, DamageTypeDescription periodDamageTypeSpecialEffect, bool instantBlindSpecialEffect = false, bool isPeriodSmokeSpecialEffect = false)
	{
		return null;
	}
}
