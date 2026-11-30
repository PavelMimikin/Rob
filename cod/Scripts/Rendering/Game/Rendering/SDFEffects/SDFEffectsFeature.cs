using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SDFEffects
{
	public class SDFEffectsFeature : ScriptableRendererFeature
	{
		public RenderPassEvent PassEvent;

		public ComputeShader SDFEffectGridShader;

		private SDFEffectsGridPass _gridPass;

		private readonly HashSet<SDFEffectView> _emitters;

		public static SDFEffectsFeature Instance { get; private set; }

		public bool IsSupported { get; private set; }

		public override void Create()
		{
		}

		public void RegisterEmitter(SDFEffectView view)
		{
		}

		public void UnregisterEmitter(SDFEffectView view)
		{
		}

		public void SetEffectsEnabledIfSupported(bool enabled)
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		private void EnsureGridPass()
		{
		}

		private void ReleaseGridPass()
		{
		}

		public void DrawGizmos()
		{
		}
	}
}
