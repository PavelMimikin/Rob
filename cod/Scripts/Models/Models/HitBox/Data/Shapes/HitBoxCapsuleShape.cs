using System.Numerics;

namespace Models.HitBox.Data.Shapes
{
	public struct HitBoxCapsuleShape
	{
		public Vector3 Position;

		public Vector3 Up;

		public float Radius;

		public float Length;

		public float MinX;

		public float MinY;

		public float MinZ;

		public float MaxX;

		public float MaxY;

		public float MaxZ;
	}
}
