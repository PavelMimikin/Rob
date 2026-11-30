using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.References.Weapon
{
	public class WeaponDamage : IWeaponDamage
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<WeaponDamageInterval> _003CIntervals_003Ek__BackingField;

		private readonly int _count;

		[CompilerGenerated]
		private readonly float _003CMaxDamageDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxRange_003Ek__BackingField;

		public IReadOnlyList<WeaponDamageInterval> Intervals
		{
			[CompilerGenerated]
			get
			{
				return _003CIntervals_003Ek__BackingField;
			}
		}

		public float MaxDamageDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDamageDistance_003Ek__BackingField;
			}
		}

		public int MaxDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDamage_003Ek__BackingField;
			}
		}

		public float MaxRange
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxRange_003Ek__BackingField;
			}
		}

		public WeaponDamage(float maxDamageDistance, int maxDamage, IReadOnlyList<WeaponDamageInterval> intervals)
		{
		}

		public int Calculate(float range)
		{
			return 0;
		}
	}
}
