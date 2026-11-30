using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Constraints.Data
{
	public struct LinearVelocityLimitationConstraintData
	{
		public Vector3 Normal;

		public PhysicsBodyId BodyId;

		public int PrevBodyConstraint;

		public int NextBodyConstraint;
	}
}
