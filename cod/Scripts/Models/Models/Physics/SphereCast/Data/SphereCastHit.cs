using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.SphereCast.Data
{
	public struct SphereCastHit
	{
		public PhysicsBodyId ContactBodyId;

		public bool ContactOverlap;

		public Vector3 ContactPosition;

		public Vector3 ContactNormal;

		public float ContactDistance;

		public byte ContactSurfaceType;

		public override string ToString()
		{
			return null;
		}
	}
}
