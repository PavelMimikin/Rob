using Unity.Mathematics;

namespace Models.Physics.Utils
{
	public struct ManifoldPointNative
	{
		public float3 WorldPositionOnA;

		public float3 WorldPositionOnB;

		public float3 LocalPositionOnA;

		public float3 LocalPositionOnB;

		public float3 WorldNormalOnB;

		public float3 LocalNormalOnA;

		public float3 LocalNormalOnB;

		public float Distance;

		public byte SurfaceTypeOnA;

		public byte SurfaceTypeOnB;
	}
}
