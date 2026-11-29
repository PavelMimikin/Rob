using System;
using Unity.Mathematics;

namespace Utils.LightProbesManager.CustomLightProbes;

[Serializable]
public struct CustomLightProbesTetrahedron(int4 positionIndices, float3x4 matrix) : IEquatable<CustomLightProbesTetrahedron>
{
	public int4 PositionIndices = default;

	public int4 Neighbors = default;

	public float3x4 Matrix = default;

	public bool Equals(CustomLightProbesTetrahedron other)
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
}
