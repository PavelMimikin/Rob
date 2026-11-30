using System.Numerics;

namespace Models.Physics.Shapes.Data
{
	public struct SphereShapeData
	{
		public float Radius;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;

		public Vector3 OffsetAABB;
	}
}
