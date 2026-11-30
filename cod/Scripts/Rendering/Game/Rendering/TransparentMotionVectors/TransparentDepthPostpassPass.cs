using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.TransparentMotionVectors
{
	public class TransparentDepthPostpassPass : ScriptableRenderPass
	{
		private class PassData
		{
			public RendererListHandle ObjectsToRender;
		}

		private readonly List<ShaderTagId> _shaderTagIdList;

		private FilteringSettings _filteringSettings;

		private RTHandle _cameraDepthTexture;

		private bool _rtInitialized;

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecutePass(PassData data, RasterGraphContext context)
		{
		}
	}
}
