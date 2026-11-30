using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Physics.Utils
{
	public struct RaycastHit
	{
		public PhysicsBodyId ContactBodyId;

		public Vector3 ContactPosition;

		public Vector3 ContactNormal;

		public float ContactSqrDistance;

		public int HitType;

		public byte SurfaceType;

		public override string ToString()
		{
			return null;
		}
	}
}
