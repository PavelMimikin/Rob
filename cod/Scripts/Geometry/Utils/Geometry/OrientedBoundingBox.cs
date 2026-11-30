using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Utils.Geometry
{
	[IsReadOnly]
	public struct OrientedBoundingBox
	{
		private const float _axisEpsilonSq = 1E-12f;

		private const float _intervalEpsilon = 1E-06f;

		[CompilerGenerated]
		private readonly float3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float3 _003CHalfSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float3 _003CAxisX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float3 _003CAxisY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float3 _003CAxisZ_003Ek__BackingField;

		public float3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public float3 HalfSize
		{
			[CompilerGenerated]
			get
			{
				return _003CHalfSize_003Ek__BackingField;
			}
		}

		public float3 AxisX
		{
			[CompilerGenerated]
			get
			{
				return _003CAxisX_003Ek__BackingField;
			}
		}

		public float3 AxisY
		{
			[CompilerGenerated]
			get
			{
				return _003CAxisY_003Ek__BackingField;
			}
		}

		public float3 AxisZ
		{
			[CompilerGenerated]
			get
			{
				return _003CAxisZ_003Ek__BackingField;
			}
		}

		private float Magnitude
		{
			get
			{
				return 0f;
			}
		}

		private quaternion Rotation
		{
			get
			{
				return default(quaternion);
			}
		}

		public float GetMaxYWS()
		{
			return 0f;
		}

		public OrientedBoundingBox(Transform transform)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(OrientedBoundingBoxData data)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(TransformAccess transform, OrientedBoundingBoxData data)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(Transform transform, OrientedBoundingBoxData data)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(float3 position, quaternion rotation, float3 scale)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(Bounds bounds)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(Transform transform, Bounds meshBounds)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		public OrientedBoundingBox(Transform transform, BoxCollider boxCollider)
		{
			_003CPosition_003Ek__BackingField = default(float3);
			_003CHalfSize_003Ek__BackingField = default(float3);
			_003CAxisX_003Ek__BackingField = default(float3);
			_003CAxisY_003Ek__BackingField = default(float3);
			_003CAxisZ_003Ek__BackingField = default(float3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Contains(float3 point)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Encapsulates(OrientedBoundingBox obb)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool Encapsulates(ReadOnlySpan<float3> obb2Vertices)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Intersects(float3 a, float3 b, float3 c)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool OverlapOnAxis(float3 axis, float3 a, float3 b, float3 c, ReadOnlySpan<float3> obbVertices)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private float2 GetInterval(float3 axis, ReadOnlySpan<float3> vertex)
		{
			return default(float2);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private float2 GetInterval(float3 a, float3 b, float3 c, float3 axis)
		{
			return default(float2);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Intersects(OrientedBoundingBox obb2, out float factorOfIntersection)
		{
			factorOfIntersection = default(float);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool OverlapOnAxis(float3 axis, ReadOnlySpan<float3> obbVertices, ReadOnlySpan<float3> obb2Vertices, out float2 obbInterval, out float2 obb2Interval)
		{
			obbInterval = default(float2);
			obb2Interval = default(float2);
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Intersects(OrientedBoundingBox obb2)
		{
			return false;
		}

		private float3 Axis(int id)
		{
			return default(float3);
		}

		private void GetVertices(Span<float3> obbVertices)
		{
		}

		public Bounds ToBounds()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		public float4x4 CalculateTRS()
		{
			return default(float4x4);
		}

		public void DrawUsingGizmos()
		{
		}

		public void DrawUsingGizmos(Color color)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static quaternion NormalizeQuaternion(quaternion quaternion)
		{
			return default(quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CalculateTransformedAxesAndHalfSize(float4x4 localToWorld, quaternion transformRotation, quaternion dataRotation, float3 dataScale, out float3 halfSize, out float3 axisX, out float3 axisY, out float3 axisZ)
		{
			halfSize = default(float3);
			axisX = default(float3);
			axisY = default(float3);
			axisZ = default(float3);
		}
	}
}
