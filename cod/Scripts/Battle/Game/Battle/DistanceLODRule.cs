using System;

namespace Game.Battle
{
	public class DistanceLODRule : LODRule
	{
		private readonly Func<float> _sqrDistanceFunc;

		private readonly float _sqrMaxDistance;

		public DistanceLODRule(float maxDistance, Func<float> sqrDistanceFunc)
		{
		}

		public override bool CanUpdate()
		{
			return false;
		}
	}
}
