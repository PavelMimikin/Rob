using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;
using Utils.InstancedRendering.Data;
using Utils.InstancedRendering.SharedJobs;

namespace Utils.InstancedRendering.Indirect
{
	public class InstancedRendererIndirect : InstancedRendererBase
	{
		private readonly InstancedRendererIndirectData[] _instancedRendererIndirectDataPerPrototype;

		private readonly List<InstancedIndirectBatch> _batches;

		public InstancedRendererIndirect(List<InstancedPrototype> instancedPrototypes, InstancedRendererIndirectData[] instancedRendererIndirectDataPerPrototype, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, bool sortInstancesFrontToBack, Shader depthPrePassShader)
			: base(null, null, false, false, 0f, 0f, 0u, false)
		{
		}

		public override Material[] GetMaterials()
		{
			return null;
		}

		protected override void Draw()
		{
		}

		protected override ReadOnly<float4> GetPositionsAndScalesPerPrototype(int prototypeIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnly<float4>);
		}

		protected override void ConfigureWriteInstancesJob(int prototypeIndex, bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob)
		{
		}

		protected override void ConfigureSortFrontToBackJob(int prototypeIndex, bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob)
		{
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
