using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.References.Grenade.GrenadeDamage
{
	public class GrenadeInstantDamage : IGrenadeInstantDamage
	{
		[CompilerGenerated]
		private readonly float _003CMaxDamageDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<GrenadeDamageInterval> _003CIntervals_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIntervalsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxRange_003Ek__BackingField;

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

		public IReadOnlyList<GrenadeDamageInterval> Intervals
		{
			[CompilerGenerated]
			get
			{
				return _003CIntervals_003Ek__BackingField;
			}
		}

		public int IntervalsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CIntervalsCount_003Ek__BackingField;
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

		public GrenadeInstantDamage(float maxDamageDistance, int maxDamage, IReadOnlyList<GrenadeDamageInterval> intervals)
		{
		}

		public int Calculate(float range)
		{
			return 0;
		}
	}
}
