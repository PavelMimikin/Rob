using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.InstancedRendering.Data;

public struct InstancedRendererData : INativeDisposable, IDisposable
{
	private NativeList<float4> _positionsAndScales = default;

	private NativeList<float> _lodSwitchOffsetFactors = default;

	private NativeList<Vector4> _colors = default;

	private NativeList<Matrix4x4> _transforms = default;

	public readonly int Count => 0;

	public InstancedRendererData(InstancesPerPrototype instancesPerPrototype, float lodSwitchOffsetHalfDistance)
	{
	}

	public InstancedRendererData(NativeList<float4> positionsAndScales, NativeList<float> lodSwitchOffsetFactors, NativeList<Vector4> colors, NativeList<Matrix4x4> transforms)
	{
	}

	public ReadOnly<float4> GetPositionsAndScales()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public ReadOnly<float> GetLodSwitchOffsetFactors()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public NativeArray<Vector4> GetColors()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public NativeArray<Matrix4x4> GetTransforms()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void Dispose()
	{
	}
}
