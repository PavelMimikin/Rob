using System.Numerics;

namespace Models.Physics.StaticShapes.Data
{
	public struct StaticBoxShapeData
	{
		public float Width;

		public float Height;

		public float Length;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;

		public Vector3 WorldPosition;

		public Quaternion WorldOrientation;
	}
}
