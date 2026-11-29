using Unity.Mathematics;

namespace UnityEngine.Rendering.RadeonRays;

internal struct Transform(float4 row0, float4 row1, float4 row2)
{
	public float4 row0 = default;

	public float4 row1 = default;

	public float4 row2 = default;

	public static Transform Identity()
	{
		return default;
	}

	public static Transform Translation(float3 translation)
	{
		return default;
	}

	public static Transform Scale(float3 scale)
	{
		return default;
	}

	public static Transform TRS(float3 translation, float3 rotation, float3 scale)
	{
		return default;
	}

	public Transform Inverse()
	{
		return default;
	}
}
