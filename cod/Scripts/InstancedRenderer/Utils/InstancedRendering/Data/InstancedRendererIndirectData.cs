using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Utils.InstancedRendering.Indirect;

namespace Utils.InstancedRendering.Data
{
	public class InstancedRendererIndirectData : INativeDisposable, IDisposable
	{
		[CompilerGenerated]
		private readonly NativeArray<float4> _003CPositionsAndScales_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NativeArray<float> _003CLodSwitchOffsetFactors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NativeArray<InstancedMeshProperties> _003CInstancesMeshProperties_003Ek__BackingField;

		public NativeArray<float4> PositionsAndScales
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPositionsAndScales_003Ek__BackingField;
			}
		}

		public NativeArray<float> LodSwitchOffsetFactors
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CLodSwitchOffsetFactors_003Ek__BackingField;
			}
		}

		public NativeArray<InstancedMeshProperties> InstancesMeshProperties
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CInstancesMeshProperties_003Ek__BackingField;
			}
		}

		public InstancedRendererIndirectData(InstancedPrototype instancedPrototype, InstancesPerPrototype instancesPerPrototype)
		{
		}

		public void Dispose()
		{
		}

		public JobHandle Dispose(JobHandle inputDeps)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}
	}
}
