using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SmokeScreenEffect
{
	public class SmokeScreenPass : ScriptableRenderPass
	{
		private static readonly int _smokeColor;

		private static readonly int _smokeDensity;

		private readonly SmokeScreenSettings _settings;

		private readonly Material _smokeScreenMaterial;

		internal SmokeScreenPass(SmokeScreenSettings settings, Material smokeScreenMaterial)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}
	}
}
