using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterRendererFeature
{
	public class WaterDepthOnlyPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle RendererListHandle;
		}

		private const string _waterDepthOnlyPassName = "WaterDepthOnly";

		private FilteringSettings _filteringSettings;

		private readonly ShaderTagId _shaderTagId;

		public WaterDepthOnlyPass(LayerMask layerMask, RenderPassEvent passEvent)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, RasterGraphContext context)
		{
		}
	}
}
