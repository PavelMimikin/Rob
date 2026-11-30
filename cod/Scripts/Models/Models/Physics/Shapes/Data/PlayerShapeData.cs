using System.Numerics;

namespace Models.Physics.Shapes.Data
{
	public struct PlayerShapeData
	{
		public float Radius;

		public float Length;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;

		public Vector3 OffsetAABB;
	}
}
