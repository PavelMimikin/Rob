using System.Numerics;

namespace Models.Physics.Shapes.Data
{
	public struct TriangleShapeData
	{
		public Vector3 WorldPositionA;

		public Vector3 WorldPositionB;

		public Vector3 WorldPositionC;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;

		public Vector3 AABBMin;

		public Vector3 AABBMax;
	}
}
