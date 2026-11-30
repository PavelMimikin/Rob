using Models.Physics.PhysicsBodies;

namespace Models.Physics.SphereCast.Data
{
	public class SphereCastBroadPhaseResult
	{
		public int BodiesCount;

		public PhysicsBodyId[] Bodies;

		public SphereCastBroadPhaseResult(int capacity = 8)
		{
		}
	}
}
