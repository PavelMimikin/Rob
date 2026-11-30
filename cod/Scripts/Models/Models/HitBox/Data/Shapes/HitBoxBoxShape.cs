using System.Numerics;

namespace Models.HitBox.Data.Shapes
{
	public struct HitBoxBoxShape
	{
		public Vector3 Position;

		public Quaternion Orientation;

		public float Width;

		public float Height;

		public float Length;

		public float MinX;

		public float MinY;

		public float MinZ;

		public float MaxX;

		public float MaxY;

		public float MaxZ;
	}
}
