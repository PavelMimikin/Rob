using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace WorldAO
{
	public class WorldAOCombineWithSSAORenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Vector4 WorldAOParams;

			public Vector4 WorldAOParams2;

			public TextureHandle TopDownDepthRT;

			public Material Material;
		}

		private readonly Material _material;

		private WorldAORenderGeometryRenderPass _worldAORenderGeometryRenderPass;

		private WorldAOVolumeComponent _volumeComponent;

		public WorldAOCombineWithSSAORenderPass(Material material)
		{
		}

		public void SetupAdditionalData(WorldAOVolumeComponent volumeComponent, WorldAORenderGeometryRenderPass worldAORenderGeometryRenderPass)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData passData, RasterGraphContext context)
		{
		}
	}
}
