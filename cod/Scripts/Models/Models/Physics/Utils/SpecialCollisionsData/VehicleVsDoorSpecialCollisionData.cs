using Models.Models.Door;
using Models.Models.Vehicle;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Utils.SpecialCollisionsData
{
	public struct VehicleVsDoorSpecialCollisionData
	{
		public VehicleModel Vehicle;

		public DoorModel Door;

		public PhysicsBodyId DoorBodyId;

		public int BroadPhaseContactId;
	}
}
