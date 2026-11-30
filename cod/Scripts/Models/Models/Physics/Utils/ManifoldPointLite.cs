using Unity.Mathematics;

namespace Models.Physics.Utils
{
	public struct ManifoldPointLite
	{
		public float3 WorldPositionOnB;

		public float3 WorldNormalOnB;

		public float Distance;
	}
}
