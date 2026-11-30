using System.Numerics;

namespace Models.Physics.StaticShapes.Data
{
	public struct StaticTriangleShapeData
	{
		public Vector3 WorldPositionA;

		public Vector3 WorldPositionB;

		public Vector3 WorldPositionC;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;
	}
}
