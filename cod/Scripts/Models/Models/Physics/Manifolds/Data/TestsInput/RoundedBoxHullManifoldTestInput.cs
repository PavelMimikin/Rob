using System.Numerics;
using Models.Physics.Shapes.Hull;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct RoundedBoxHullManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public Vector3 Size1;

		public float RoundRadius1;

		public byte SurfaceType1;

		public Vector3 Position2;

		public Quaternion Orientation2;

		public HullDataPointer Hull2;

		public byte SurfaceType2;
	}
}
