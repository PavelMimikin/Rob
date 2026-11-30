using System.Numerics;
using Models.Physics.Shapes.Hull;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct HullTriangleManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public HullDataPointer Hull1;

		public byte SurfaceType1;

		public Vector3 A2;

		public Vector3 B2;

		public Vector3 C2;

		public byte SurfaceType2;
	}
}
