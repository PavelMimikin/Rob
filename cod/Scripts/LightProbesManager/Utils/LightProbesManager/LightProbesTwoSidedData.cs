using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Utils.LightProbesManager
{
	[IsReadOnly]
	public struct LightProbesTwoSidedData : IEquatable<LightProbesTwoSidedData>
	{
		public readonly bool TwoSidedMode;

		public readonly float3 PlanePosition;

		public readonly float3 PlaneNormal;

		public readonly float BlendStart;

		public readonly float BlendEnd;

		public LightProbesTwoSidedData(bool twoSidedMode, float3 planePosition, float3 planeNormal, float blendStart, float blendEnd)
		{
			TwoSidedMode = false;
			PlanePosition = default(float3);
			PlaneNormal = default(float3);
			BlendStart = 0f;
			BlendEnd = 0f;
		}

		public bool Equals(LightProbesTwoSidedData other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(LightProbesTwoSidedData left, LightProbesTwoSidedData right)
		{
			return false;
		}

		public static bool operator !=(LightProbesTwoSidedData left, LightProbesTwoSidedData right)
		{
			return false;
		}
	}
}
