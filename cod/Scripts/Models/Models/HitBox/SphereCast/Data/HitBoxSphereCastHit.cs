using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.HitBox.SphereCast.Data
{
	public struct HitBoxSphereCastHit
	{
		public PhysicsBodyId ContactBodyId;

		public int ContactHitBoxId;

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
