using System;
using Models.References.Damage;
using Models.References.Grenade.GrenadeDamage;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Grenade;

[BinarySerializable]
public class GrenadeDescription : MyEnumItem
{
	public long TriggerTimer { get; }

	public int PeriodsCount { get; }

	public int PeriodDuration { get; }

	public IGrenadeInstantDamage InstantDamage { get; }

	public float SpecialEffectsRadius { get; }

	public bool InstantBlindSpecialEffect { get; }

	public bool IsPeriodSmokeSpecialEffect { get; }

	public int PeriodDamageSpecialEffect { get; }

	public Func<DamageTypeDescription> PeriodDamageTypeSpecialEffectFunc { get; }

	public DamageTypeDescription PeriodDamageTypeSpecialEffect => null;

	public bool IsMustSleepOnTrigger { get; }

	public bool IsPeriodDamageSpecialEffect { get; }

	public GrenadeDescription(string id, int index, long triggerTimer, IGrenadeInstantDamage? instantDamage, float specialEffectsRadius, bool instantBlindSpecialEffect, int periodsCount, int periodDuration, bool isPeriodSmokeSpecialEffect, int periodDamageSpecialEffect, Func<DamageTypeDescription> periodDamageTypeSpecialEffectFunc)
		: base(null, 0)
	{
	}
}
