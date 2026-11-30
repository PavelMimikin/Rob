using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	public static class DrawScreenSpaceUIPassExtension
	{
		private static readonly int _sceneTextureId;

		private static int _frameSceneTextureIsSet;

		private static bool _sceneTextureIsSet;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void ResetForceAmbientProbe()
		{
		}

		public static void SetSceneTexture()
		{
		}

		public static void UseSceneTextureIfSet(IBaseRenderGraphBuilder builder)
		{
		}
	}
}
