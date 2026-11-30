using System.Numerics;

namespace Game.Battle.Entities.Grenade.Models
{
	public class GrenadeDataInterpolationModel
	{
		public Vector3 SourcePosition;

		public Vector3 SourceVelocity;

		public long SourceTs;

		public bool IsSleeping;

		public bool IsTriggered;

		public bool IsStartSleeping;
	}
}
