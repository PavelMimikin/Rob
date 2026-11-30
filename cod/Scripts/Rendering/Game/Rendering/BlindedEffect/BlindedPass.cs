using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.BlindedEffect
{
	public class BlindedPass : ScriptableRenderPass
	{
		private static readonly int _explosionMask;

		private static readonly int _blindedParams0;

		private static readonly int _blindedParams1;

		private static readonly int _blindedParams2;

		private static readonly int _fullBlindedColor;

		private static readonly int _burnColor;

		private static readonly int _isBlindedSeveralTimes;

		private static readonly int _flashExplosionNormalizedScreenUVSnapshot;

		private readonly BlindingSettings _settings;

		private readonly Material _blindedMaterial;

		internal BlindedPass(BlindingSettings settings, Material blinding)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void BlitBackIfNeeded(RenderGraph renderGraph, UniversalResourceData resourceData, TextureHandle blindedResult, TextureHandle cameraTargetAttachment)
		{
		}
	}
}
