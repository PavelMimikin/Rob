using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Constraints.Data
{
	public struct StaticContactConstraintData
	{
		public Vector3 WorldOffsetA;

		public Vector3 WorldNormalOnB;

		public float Error;

		public float ErrorCorrection;

		public float Restitution;

		public PhysicsBodyId BodyId;

		public int PrevBodyConstraint;

		public int NextBodyConstraint;
	}
}
