using Models.Physics.PhysicsBodies;

namespace Models.HitBox.SphereCast.Data
{
	public class HitBoxSphereCastBroadPhaseResult
	{
		public int HitBoxCount;

		public int[] HitBoxes;

		public PhysicsBodyId[] Bodies;

		public HitBoxSphereCastBroadPhaseResult(int capacity = 8)
		{
		}
	}
}
