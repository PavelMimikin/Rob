using System.Numerics;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct BoxBoxManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public Vector3 Size1;

		public byte SurfaceType1;

		public Vector3 Position2;

		public Quaternion Orientation2;

		public Vector3 Size2;

		public byte SurfaceType2;
	}
}
