using System;
using Models.References.Colliders;
using References.Attributes;

namespace Models.References.DamageZone;

[BinarySerializable]
public class DamageZoneDescription
{
	public CollidersDescription Colliders { get; }

	public Func<DamageZoneEffectDescription> EffectFunc { get; }

	public DamageZoneEffectDescription Effect => null;

	public DamageZoneDescription(CollidersDescription colliders, Func<DamageZoneEffectDescription> effectFunc)
	{
	}

	public static DamageZoneDescription New(CollidersDescription colliders, DamageZoneEffectDescription effect)
	{
		return null;
	}
}
