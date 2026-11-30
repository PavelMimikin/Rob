using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using Utils.Geometry;
using Utils.InstancedRendering.Data;
using Utils.InstancedRendering.SharedJobs;

namespace Utils.InstancedRendering.Basic
{
	public class InstancedRenderer : InstancedRendererBase
	{
		private readonly InstancedRendererData[] _instancedRendererDataPerPrototype;

		private readonly Material[][] _depthPrePassMaterialsPerPrototype;

		private readonly List<InstancedBatch> _depthPrePassInstancedBatches;

		private readonly List<InstancedBatch> _instancedBatches;

		private readonly List<InstancedBatch> _shadowInstancedBatches;

		private readonly bool _isDebugLodsEnabled;

		public InstancedRenderer(List<InstancedPrototype> instancedPrototypes, InstancedRendererData[] instancedRendererDataPerPrototype, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, bool sortInstancesFrontToBack, Shader depthPrePassShader)
			: base(null, null, false, false, 0f, 0f, 0u, false)
		{
		}

		public override Material[] GetMaterials()
		{
			return null;
		}

		protected override void ConfigureWriteInstancesJob(int prototypeIndex, bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob)
		{
		}

		protected override void ConfigureSortFrontToBackJob(int prototypeIndex, bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob)
		{
		}

		protected override void Draw()
		{
		}

		private int PrepareBatches(List<InstancedBatch> batches, NativeArray<Instance>[] visibleInstancesPerPrototype, NativeArray<int>[] lodStartsPerPrototype, NativeArray<int>[] lodCountsPerPrototype, Material[][] depthPrePassMaterialsPerPrototype = null)
		{
			return 0;
		}

		private Material[][] CreateDepthPrePassMaterials(Shader depthPrePassShader)
		{
			return null;
		}

		private void DrawBatches(List<InstancedBatch> batches, ShadowCastingMode shadowCastingMode, bool isDepthPrePass)
		{
		}

		protected override ReadOnly<float4> GetPositionsAndScalesPerPrototype(int prototypeIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnly<float4>);
		}

		protected override ReadOnly<float> GetLodSwitchOffsetFactorsPerPrototype(int prototypeIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnly<float>);
		}

		public override void DrawGizmos()
		{
		}

		public override void Dispose()
		{
		}
	}
}
