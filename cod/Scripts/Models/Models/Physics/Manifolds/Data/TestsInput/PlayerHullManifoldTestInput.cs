using System.Numerics;
using Models.Physics.Shapes.Hull;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct PlayerHullManifoldTestInput
	{
		public Vector3 Position1;

		public float Length1;

		public float Radius1;

		public byte SurfaceType1;

		public Vector3 Position2;

		public Quaternion Orientation2;

		public HullDataPointer Hull2;

		public byte SurfaceType2;
	}
}
