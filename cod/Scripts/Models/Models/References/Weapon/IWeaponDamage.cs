using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public interface IWeaponDamage
	{
		float MaxDamageDistance { get; }

		int MaxDamage { get; }

		float MaxRange { get; }

		IReadOnlyList<WeaponDamageInterval> Intervals { get; }

		int Calculate(float range);
	}
}
