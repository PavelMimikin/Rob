using System.Collections.Generic;

namespace Models.References.Grenade.GrenadeDamage;

public class GrenadeInstantDamage : IGrenadeInstantDamage
{
	public float MaxDamageDistance { get; }

	public int MaxDamage { get; }

	public IReadOnlyList<GrenadeDamageInterval> Intervals { get; }

	public int IntervalsCount { get; }

	public float MaxRange { get; }

	public GrenadeInstantDamage(float maxDamageDistance, int maxDamage, IReadOnlyList<GrenadeDamageInterval> intervals)
	{
	}

	public int Calculate(float range)
	{
		return 0;
	}
}
