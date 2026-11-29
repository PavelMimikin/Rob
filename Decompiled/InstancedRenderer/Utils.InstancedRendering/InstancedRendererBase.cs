using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;
using Utils.InstancedRendering.Data;
using Utils.InstancedRendering.SharedJobs;

namespace Utils.InstancedRendering;

public abstract class InstancedRendererBase : IDisposable
{
	private const int _instancesCullingPartitionSize = 1024;

	private const float _crossFadeDistance = 5f;

	private const float _nearCullDistanceFadeDistance = 10f;

	protected readonly int[] MaxInstancesVisibleInRuntimePerPrototype;

	protected readonly List<InstancedPrototype> InstancedPrototypes;

	protected readonly uint RenderingLayerMask;

	protected readonly NativeArray<Instance>[] VisibleInstances;

	protected readonly NativeArray<int>[] LodStartsPerPrototype;

	protected readonly NativeArray<int>[] LodCountsPerPrototype;

	protected readonly NativeArray<Bounds>[] LodBoundsPerPrototype;

	protected readonly NativeArray<Instance>[] ShadowVisibleInstances;

	protected readonly NativeArray<int>[] ShadowLodStartsPerPrototype;

	protected readonly NativeArray<int>[] ShadowLodCountsPerPrototype;

	protected readonly NativeArray<Bounds>[] ShadowLodBoundsPerPrototype;

	protected readonly bool IsShadowsEnabled;

	protected Camera Camera;

	private readonly float _distanceForLodCalculations;

	private readonly bool _isLodCrossFadeEnabled;

	private readonly float _visibleDistanceFactor;

	private readonly int _prototypesCount;

	private readonly List<OrientedBoundingRect> _dynamicCullingRects;

	private NativeList<OrientedBoundingRect> _nativeDynamicCullingRects;

	private readonly NativeArray<float>[] _maxVisibleDistancePerLodPerPrototype;

	private readonly bool _sortInstancesFrontToBack;

	private readonly CameraPlanes _cameraPlanes;

	private NativeList<Plane> _shadowPlanes;

	private NativeArray<JobHandle> _combinedJobHandle;

	private readonly NativeArray<int>[] _countsPerPartitionPerLodPerPrototype;

	private readonly NativeArray<int>[] _writeOffsetsPerPartitionPerLodPerPrototype;

	private readonly NativeArray<Bounds>[] _boundsPerPartitionPerLodPerPrototype;

	private readonly NativeArray<int>[] _shadowCountsPerPartitionPerLodPerPrototype;

	private readonly NativeArray<int>[] _shadowWriteOffsetsPerPartitionPerLodPerPrototype;

	private readonly NativeArray<Bounds>[] _shadowBoundsPerPartitionPerLodPerPrototype;

	private readonly NativeArray<InstanceDrawData>[] _emptyDrawDataPerPrototype;

	private bool _batchesPrepared;

	public JobHandle JobHandle
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int CurrentlyRenderedInstancesCount { get; protected set; }

	protected Camera CameraForDrawCalls => null;

	public abstract Material[] GetMaterials();

	protected abstract void ConfigureWriteInstancesJob(int prototypeIndex, bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob);

	protected abstract void ConfigureSortFrontToBackJob(int prototypeIndex, bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob);

	protected abstract void Draw();

	public abstract void DrawGizmos();

	protected abstract ReadOnly<float4> GetPositionsAndScalesPerPrototype(int prototypeIndex);

	protected abstract ReadOnly<float> GetLodSwitchOffsetFactorsPerPrototype(int prototypeIndex);

	protected InstancedRendererBase(List<InstancedPrototype> instancedPrototypes, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, bool sortInstancesFrontToBack)
	{
	}

	public void Update(int maxLodFromSettings, float lodBias, Light mainLight, float shadowsDistance)
	{
	}

	public void LateUpdate()
	{
	}

	public bool PrototypeDistancesAreSame(Span<float2> visibleDistance, Span<float> lodSwitchOffsetHalfDistance)
	{
		return false;
	}

	private JobHandle ScheduleInstancesCulling(int maxLodFromSettings, float lodBias, Light mainLight, float shadowsDistance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private JobHandle ScheduleCullingPass(int prototypeIndex, int maxLodIndex, float lodBias, float3 cameraPosition, ReadOnly<float4> positionsAndScalesPerPrototype, ReadOnly<float> lodSwitchOffsetFactorsPerPrototype, float cullDistance, float forwardPassCullDistance, bool useShadowPlanes, NativeArray<Instance> visibleInstances, NativeArray<int> lodStarts, NativeArray<int> lodCounts, NativeArray<Bounds> lodBounds, NativeArray<int> counts, NativeArray<int> writeOffsets, NativeArray<Bounds> partitionBounds, NativeArray<float> maxVisibleDistancePerLod, int cullingPartitionCount, int cullingTempArraysLength, int emptyDrawDataPerPrototypeStartIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private void UpdateShadowPlanes(Light mainLight, float shadowsDistance)
	{
	}

	private void CalculateVisibilityDistance(int maxLodIndex, float lodBias, int prototypeIndex, out float visibleDistance, out NativeArray<float> maxVisibleDistancePerLod)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		visibleDistance = default;
		maxVisibleDistancePerLod = default;
	}

	private void GetPerPrototypeData(int prototypeIndex, out ReadOnly<float4> positionsAndScalesPerPrototype, out ReadOnly<float> lodSwitchOffsetFactorsPerPrototype)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		positionsAndScalesPerPrototype = default;
		lodSwitchOffsetFactorsPerPrototype = default;
	}

	protected int GetVisibleInstancesCapacity(int sourceInstancesCapacity, int lodsCount)
	{
		return 0;
	}

	private static NativeArray<Instance> EnsureVisibleInstancesCapacity(NativeArray<Instance> instances, int requiredLength)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private static void EnsureCullingTempArraysCapacity(int prototypeIndex, int requiredLength, NativeArray<int>[] countsPerPartitionPerLodPerPrototype, NativeArray<int>[] writeOffsetsPerPartitionPerLodPerPrototype, NativeArray<Bounds>[] boundsPerPartitionPerLodPerPrototype)
	{
	}

	private static int GetInstancesCullingPartitionCount(int instancesCount)
	{
		return 0;
	}

	private int GetMaxInstancesVisibleInRuntime(int2[] distanceToMaxInstancesVisibleInRuntime, float2 visibleDistance, float visibleDistanceFactor)
	{
		return 0;
	}

	private static void ClearVisibilityState(NativeArray<int> lodStarts, NativeArray<int> lodCounts, NativeArray<Bounds> lodBounds)
	{
	}

	public virtual void Dispose()
	{
	}
}
