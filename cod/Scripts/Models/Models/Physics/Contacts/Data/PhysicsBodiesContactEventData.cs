using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Contacts.Data
{
	public struct PhysicsBodiesContactEventData
	{
		public PhysicsBodyId BodyId1;

		public PhysicsBodyId BodyId2;

		public Vector3 ContactNormalOnBody2;
	}
}
