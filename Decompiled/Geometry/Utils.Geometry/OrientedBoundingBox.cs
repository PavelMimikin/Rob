using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Utils.Geometry;

public readonly struct OrientedBoundingBox
{
	private const float _axisEpsilonSq = 1E-12f;

	private const float _intervalEpsilon = 1E-06f;

	public float3 Position { get; } = default;

	public float3 HalfSize { get; } = default;

	public float3 AxisX { get; } = default;

	public float3 AxisY { get; } = default;

	public float3 AxisZ { get; } = default;

	private float Magnitude => 0f;

	private quaternion Rotation => default;

	public float GetMaxYWS()
	{
		return 0f;
	}

	public OrientedBoundingBox(Transform transform)
	{
	}

	public OrientedBoundingBox(OrientedBoundingBoxData data)
	{
	}

	public OrientedBoundingBox(TransformAccess transform, OrientedBoundingBoxData data)
	{
	}

	public OrientedBoundingBox(Transform transform, OrientedBoundingBoxData data)
	{
	}

	public OrientedBoundingBox(float3 position, quaternion rotation, float3 scale)
	{
	}

	public OrientedBoundingBox(Bounds bounds)
	{
	}

	public OrientedBoundingBox(Transform transform, Bounds meshBounds)
	{
	}

	public OrientedBoundingBox(Transform transform, BoxCollider boxCollider)
	{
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
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private float2 GetInterval(float3 a, float3 b, float3 c, float3 axis)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Intersects(OrientedBoundingBox obb2, out float factorOfIntersection)
	{
		factorOfIntersection = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool OverlapOnAxis(float3 axis, ReadOnlySpan<float3> obbVertices, ReadOnlySpan<float3> obb2Vertices, out float2 obbInterval, out float2 obb2Interval)
	{
		obbInterval = default;
		obb2Interval = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Intersects(OrientedBoundingBox obb2)
	{
		return false;
	}

	private float3 Axis(int id)
	{
		return default;
	}

	private void GetVertices(Span<float3> obbVertices)
	{
	}

	public Bounds ToBounds()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public float4x4 CalculateTRS()
	{
		return default;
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
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void CalculateTransformedAxesAndHalfSize(float4x4 localToWorld, quaternion transformRotation, quaternion dataRotation, float3 dataScale, out float3 halfSize, out float3 axisX, out float3 axisY, out float3 axisZ)
	{
		halfSize = default;
		axisX = default;
		axisY = default;
		axisZ = default;
	}
}
