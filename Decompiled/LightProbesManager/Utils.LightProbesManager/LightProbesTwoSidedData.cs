using System;
using Unity.Mathematics;

namespace Utils.LightProbesManager;

public readonly struct LightProbesTwoSidedData(bool twoSidedMode, float3 planePosition, float3 planeNormal, float blendStart, float blendEnd) : IEquatable<LightProbesTwoSidedData>
{
	public readonly bool TwoSidedMode = false;

	public readonly float3 PlanePosition = default;

	public readonly float3 PlaneNormal = default;

	public readonly float BlendStart = 0f;

	public readonly float BlendEnd = 0f;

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
