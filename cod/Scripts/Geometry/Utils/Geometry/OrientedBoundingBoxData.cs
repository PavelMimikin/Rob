using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.Geometry
{
	[Serializable]
	public struct OrientedBoundingBoxData : IEquatable<OrientedBoundingBoxData>
	{
		public float3 Position;

		public quaternion Rotation;

		public float3 Scale;

		public OrientedBoundingBoxData(Bounds bounds)
		{
			Position = default(float3);
			Rotation = default(quaternion);
			Scale = default(float3);
		}

		public OrientedBoundingBoxData(Vector3 position, Quaternion rotation, Vector3 size)
		{
			Position = default(float3);
			Rotation = default(quaternion);
			Scale = default(float3);
		}

		public OrientedBoundingBoxData(Transform transform)
		{
			Position = default(float3);
			Rotation = default(quaternion);
			Scale = default(float3);
		}

		public OrientedBoundingBoxData(Transform transform, Bounds meshBounds)
		{
			Position = default(float3);
			Rotation = default(quaternion);
			Scale = default(float3);
		}

		public OrientedBoundingBoxData(Transform transform, BoxCollider boxCollider)
		{
			Position = default(float3);
			Rotation = default(quaternion);
			Scale = default(float3);
		}

		[IsReadOnly]
		public float4x4 CalculateTRS()
		{
			return default(float4x4);
		}

		public bool Equals(OrientedBoundingBoxData other)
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

		public static bool operator ==(OrientedBoundingBoxData a, OrientedBoundingBoxData b)
		{
			return false;
		}

		public static bool operator !=(OrientedBoundingBoxData a, OrientedBoundingBoxData b)
		{
			return false;
		}
	}
}
