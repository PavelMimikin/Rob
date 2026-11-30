using System;

namespace Game.Battle.Role
{
	[Serializable]
	public struct DistanceRange
	{
		public float Show;

		public float Hide;

		public DistanceRange Sqr()
		{
			return default(DistanceRange);
		}

		public bool IsInRange(float distance, bool wasInRange)
		{
			return false;
		}
	}
}
