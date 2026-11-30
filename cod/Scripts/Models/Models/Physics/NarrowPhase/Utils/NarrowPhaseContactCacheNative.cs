using Unity.Mathematics;

namespace Models.Physics.NarrowPhase.Utils
{
	public struct NarrowPhaseContactCacheNative
	{
		public float3 Position1;

		public quaternion Orientation1;

		public float3 Position2;

		public quaternion Orientation2;

		public bool HasContact;

		public int FeatureCode;
	}
}
