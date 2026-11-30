using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterRendererFeature
{
	public class WaterShadingPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle RendererListHandle;
		}

		private const string _waterShadingPassName = "WaterShading";

		private readonly ShaderTagId _shaderTagId;

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, RasterGraphContext context)
		{
		}
	}
}
