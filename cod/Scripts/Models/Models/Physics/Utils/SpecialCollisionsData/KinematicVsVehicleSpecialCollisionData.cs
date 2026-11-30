using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsController;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Utils.SpecialCollisionsData
{
	public struct KinematicVsVehicleSpecialCollisionData
	{
		public KinematicObjectsControllerModel KinematicObjectsController;

		public KinematicObjectModel KinematicObject;

		public PhysicsBodyId VehicleBodyId;

		public int BroadPhaseContactId;

		public bool Inverted;
	}
}
