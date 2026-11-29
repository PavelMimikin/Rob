using System.Collections.Generic;

namespace Models.References.Weapon;

public class WeaponDamage : IWeaponDamage
{
	private readonly int _count;

	public IReadOnlyList<WeaponDamageInterval> Intervals { get; }

	public float MaxDamageDistance { get; }

	public int MaxDamage { get; }

	public float MaxRange { get; }

	public WeaponDamage(float maxDamageDistance, int maxDamage, IReadOnlyList<WeaponDamageInterval> intervals)
	{
	}

	public int Calculate(float range)
	{
		return 0;
	}
}
