using System;
using Unity.Mathematics;

namespace Utils.LightProbesManager.CustomLightProbes
{
	[Serializable]
	public struct CustomLightProbesTetrahedron : IEquatable<CustomLightProbesTetrahedron>
	{
		public int4 PositionIndices;

		public int4 Neighbors;

		public float3x4 Matrix;

		public CustomLightProbesTetrahedron(int4 positionIndices, float3x4 matrix)
		{
			PositionIndices = default(int4);
			Neighbors = default(int4);
			Matrix = default(float3x4);
		}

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
}
