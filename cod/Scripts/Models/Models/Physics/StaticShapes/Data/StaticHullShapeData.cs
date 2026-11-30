using System.Numerics;

namespace Models.Physics.StaticShapes.Data
{
	public struct StaticHullShapeData
	{
		public int HullDataId;

		public Vector3 WorldPosition;

		public Quaternion WorldOrientation;

		public byte SurfaceType;

		public int HitType;

		public float Restitution;

		public float Friction;
	}
}
