using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;

namespace Game.Rendering.CopySceneColor
{
	public class CopySceneColorRenderPass : CopyColorPass
	{
		public CopySceneColorRenderPass(RenderPassEvent evt, Material samplingMaterial, Material copyColorMaterial)
			: base(RenderPassEvent.BeforeRendering, null)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}
	}
}
