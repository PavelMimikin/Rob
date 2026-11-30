using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsController;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Utils.SpecialCollisionsData
{
	public struct KinematicVsCharacterSpecialCollisionData
	{
		public KinematicObjectsControllerModel KinematicObjectsController;

		public KinematicObjectModel KinematicObject;

		public PhysicsBodyId CharacterBodyId;

		public int BroadPhaseContactId;

		public bool Inverted;
	}
}
