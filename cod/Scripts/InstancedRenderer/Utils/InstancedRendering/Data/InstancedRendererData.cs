using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.InstancedRendering.Data
{
	public struct InstancedRendererData : INativeDisposable, IDisposable
	{
		private NativeList<float4> _positionsAndScales;

		private NativeList<float> _lodSwitchOffsetFactors;

		private NativeList<Vector4> _colors;

		private NativeList<Matrix4x4> _transforms;

		public int Count
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public InstancedRendererData(InstancesPerPrototype instancesPerPrototype, float lodSwitchOffsetHalfDistance)
		{
			_positionsAndScales = default(NativeList<float4>);
			_lodSwitchOffsetFactors = default(NativeList<float>);
			_colors = default(NativeList<Vector4>);
			_transforms = default(NativeList<Matrix4x4>);
		}

		public InstancedRendererData(NativeList<float4> positionsAndScales, NativeList<float> lodSwitchOffsetFactors, NativeList<Vector4> colors, NativeList<Matrix4x4> transforms)
		{
			_positionsAndScales = default(NativeList<float4>);
			_lodSwitchOffsetFactors = default(NativeList<float>);
			_colors = default(NativeList<Vector4>);
			_transforms = default(NativeList<Matrix4x4>);
		}

		public ReadOnly<float4> GetPositionsAndScales()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnly<float4>);
		}

		public ReadOnly<float> GetLodSwitchOffsetFactors()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnly<float>);
		}

		public NativeArray<Vector4> GetColors()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<Vector4>);
		}

		public NativeArray<Matrix4x4> GetTransforms()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<Matrix4x4>);
		}

		public JobHandle Dispose(JobHandle inputDeps)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void Dispose()
		{
		}
	}
}
