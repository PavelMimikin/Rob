using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.SoftwareOcclusionCulling.Data;

public readonly struct OcclusionObject
{
	private readonly quaternion _rotation = default;

	private readonly float3 _scale = default;

	private readonly float3 _boundsSize = default;

	public readonly float3 Position = default;

	public OcclusionObject(Transform transform)
	{
	}

	public OcclusionObject(Transform transform, Vector3 boundsSize)
	{
	}

	public OcclusionObject(OrientedBoundingBoxData orientedBoundingBoxData)
	{
	}

	public OcclusionObject(OrientedBoundingBox orientedBoundingBox)
	{
	}

	public OcclusionObject(float3 position, quaternion rotation, float3 scale)
	{
	}

	public OcclusionObject(float3 position, quaternion rotation, float3 scale, float3 boundsSize)
	{
	}

	public bool Contains(float3 position)
	{
		return false;
	}

	public float4x4 CalculateTRS()
	{
		return default;
	}

	public Bounds GetBounds()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static float3 GetBoundsSize(quaternion rotation, float3 scale)
	{
		return default;
	}

	private static quaternion NormalizeQuaternion(quaternion quaternion)
	{
		return default;
	}
}
