using References.Attributes;

namespace Models.References.Melee;

[BinarySerializable]
public class MeleeAttackConfig
{
	public long AttackTime { get; }

	public long CooldownTime { get; }

	public int Damage { get; }

	public int DamageHead { get; }

	public float Range { get; }

	public float SqrRange { get; }

	public float CastHeightStand { get; }

	public float CastHeightCrouch { get; }

	public float CastLength { get; }

	public float CastRadius { get; }

	public float MaxTargetYawCos { get; }

	public MeleeAttackConfig(long attackTime, long cooldownTime, int damage, int damageHead, float castHeightStand, float castHeightCrouch, float castLength, float castRadius, float maxTargetYawCos)
	{
	}
}
