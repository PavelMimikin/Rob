using System.Numerics;

namespace Models.Physics.Manifolds.Data.TestsInput
{
	public struct RoundedBoxCapsuleManifoldTestInput
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public Vector3 Size1;

		public float RoundRadius1;

		public byte SurfaceType1;

		public Vector3 Position2;

		public Quaternion Orientation2;

		public float Length2;

		public float Radius2;

		public byte SurfaceType2;
	}
}
