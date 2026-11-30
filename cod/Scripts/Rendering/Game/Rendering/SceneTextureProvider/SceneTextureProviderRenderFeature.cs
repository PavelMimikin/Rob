using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SceneTextureProvider
{
	public class SceneTextureProviderRenderFeature : ScriptableRendererFeature
	{
		private SceneTextureProviderRenderPass _pass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
