using References.Attributes;

namespace Models.References.Character.FallDamage;

[BinarySerializable]
public class FallDamageConfig
{
	public float StartTrackVelocity { get; }

	public float DamageMinDistance { get; }

	public float DamageMaxDistance { get; }

	public int MinDamage { get; }

	public int MaxDamage { get; }

	public FallDamageConfig(float startTrackVelocity, float damageMinDistance, float damageMaxDistance, int minDamage, int maxDamage)
	{
	}
}
