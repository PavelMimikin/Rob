using System.Numerics;

namespace Models.Physics.StaticShapes.Data
{
	public struct StaticCapsuleShapeData
	{
		public float Length;

		public float Radius;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;

		public Vector3 WorldPosition;

		public Quaternion WorldOrientation;

		public Vector3 Up;
	}
}
