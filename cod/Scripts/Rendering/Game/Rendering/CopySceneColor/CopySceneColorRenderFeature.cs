using UnityEngine.Rendering.Universal;

namespace Game.Rendering.CopySceneColor
{
	public class CopySceneColorRenderFeature : ScriptableRendererFeature
	{
		private CopySceneColorRenderPass _copySceneColorRenderPass;

		public override void Create()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}
	}
}
