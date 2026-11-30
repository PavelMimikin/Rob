using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SceneTextureProvider
{
	public class SceneTextureProviderRenderPass : ScriptableRenderPass
	{
		private readonly int _sceneTextureId;

		private Material _blitMaterial;

		public void SetBlitMaterial(Material blitMaterial)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}
	}
}
