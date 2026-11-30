using System;
using Unity.Mathematics;

namespace Utils.LightProbesManager
{
	[Serializable]
	public struct LightProbeData
	{
		public float4 SHAr;

		public float4 SHAg;

		public float4 SHAb;

		public float4 SHBr;

		public float4 SHBg;

		public float4 SHBb;

		public float4 SHC;
	}
}
