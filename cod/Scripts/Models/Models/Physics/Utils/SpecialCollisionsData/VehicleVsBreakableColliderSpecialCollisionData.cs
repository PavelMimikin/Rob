using Models.Models.BreakableColliderSet;
using Models.Models.Vehicle;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Utils.SpecialCollisionsData
{
	public struct VehicleVsBreakableColliderSpecialCollisionData
	{
		public VehicleModel Vehicle;

		public BreakableColliderSetModel BreakableCollider;

		public PhysicsBodyId BreakableColliderBodyId;

		public int BroadPhaseContactId;
	}
}
