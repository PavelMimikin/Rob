using System.Numerics;
using Models.Physics.Shapes.Hull;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct HullBoxManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public HullDataPointer Hull1;

		public byte SurfaceType1;

		public Vector3 Position2;

		public Quaternion Orientation2;

		public Vector3 Size2;

		public byte SurfaceType2;

		public int ContactCachePrevIndex;

		public int ContactCacheIndex;
	}
}
