using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Constraints.Data
{
	public struct DistanceNormalConstraintData
	{
		public Vector3 PositionOffset;

		public Vector3 PlanePoint;

		public Vector3 PlaneNormal;

		public float Distance;

		public float ErrorCorrection;

		public PhysicsBodyId BodyId;

		public int PrevBodyConstraint;

		public int NextBodyConstraint;
	}
}
