using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Utils.MinimapRenderer
{
	public class MinimapRendererFeature : ScriptableRendererFeature
	{
		private MinimapRenderPass _minimapRenderPass;

		public void Initialize(RenderTexture minimapRenderTexture, Camera minimapCamera, Renderer[] mapMeshes, MinimapRenderersModel minimapRenderersModel, Rect minimapBorderRect)
		{
		}

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
