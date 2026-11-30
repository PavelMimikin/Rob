using System.Numerics;

namespace Models.HitBox.Data.Shapes
{
	public struct HitBoxHullShape
	{
		public Vector3 Position;

		public Quaternion Orientation;

		public int HullDataId;

		public float MinX;

		public float MinY;

		public float MinZ;

		public float MaxX;

		public float MaxY;

		public float MaxZ;
	}
}
