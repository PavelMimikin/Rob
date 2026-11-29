using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Utils.InstancedRendering.Indirect;

namespace Utils.InstancedRendering.Data;

public class InstancedRendererIndirectData : INativeDisposable, IDisposable
{
	public NativeArray<float4> PositionsAndScales
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public NativeArray<float> LodSwitchOffsetFactors
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public NativeArray<InstancedMeshProperties> InstancesMeshProperties
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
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
		return default;
	}
}
