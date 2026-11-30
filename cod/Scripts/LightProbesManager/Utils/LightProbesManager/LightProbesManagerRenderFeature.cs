using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Utils.LightProbesManager
{
	public class LightProbesManagerRenderFeature : ScriptableRendererFeature
	{
		private LightProbesManagerRenderPass _pass;

		private static int _actualBufferWasSetForFrame;

		public override void Create()
		{
		}

		public static void SetActualBufferForCurrentFrame()
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void ResetBufferSet()
		{
		}
	}
}
