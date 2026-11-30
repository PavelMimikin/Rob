using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.SoftwareOcclusionCulling.Data
{
	[IsReadOnly]
	public struct OcclusionObject
	{
		private readonly quaternion _rotation;

		private readonly float3 _scale;

		private readonly float3 _boundsSize;

		public readonly float3 Position;

		public OcclusionObject(Transform transform)
		{
			_rotation = default(quaternion);
			_scale = default(float3);
			_boundsSize = default(float3);
			Position = default(float3);
		}

		public OcclusionObject(Transform transform, Vector3 boundsSize)
		{
			_rotation = default(quaternion);
			_scale = default(float3);
			_boundsSize = default(float3);
			Position = default(float3);
		}

		public OcclusionObject(OrientedBoundingBoxData orientedBoundingBoxData)
		{
			_rotation = default(quaternion);
			_scale = default(float3);
			_boundsSize = default(float3);
			Position = default(float3);
		}

		public OcclusionObject(OrientedBoundingBox orientedBoundingBox)
		{
			_rotation = default(quaternion);
			_scale = default(float3);
			_boundsSize = default(float3);
			Position = default(float3);
		}

		public OcclusionObject(float3 position, quaternion rotation, float3 scale)
		{
			_rotation = default(quaternion);
			_scale = default(float3);
			_boundsSize = default(float3);
			Position = default(float3);
		}

		public OcclusionObject(float3 position, quaternion rotation, float3 scale, float3 boundsSize)
		{
			_rotation = default(quaternion);
			_scale = default(float3);
			_boundsSize = default(float3);
			Position = default(float3);
		}

		public bool Contains(float3 position)
		{
			return false;
		}

		public float4x4 CalculateTRS()
		{
			return default(float4x4);
		}

		public Bounds GetBounds()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		private static float3 GetBoundsSize(quaternion rotation, float3 scale)
		{
			return default(float3);
		}

		private static quaternion NormalizeQuaternion(quaternion quaternion)
		{
			return default(quaternion);
		}
	}
}
