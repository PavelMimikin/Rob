using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace WorldAO
{
	public class WorldAODisablePass : ScriptableRenderPass
	{
		private class PassData
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData passData, UnsafeGraphContext context)
		{
		}
	}
}
