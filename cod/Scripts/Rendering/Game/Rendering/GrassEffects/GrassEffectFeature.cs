using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.GrassEffects
{
	public class GrassEffectFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class Settings
		{
			public RenderPassEvent PassEvent;

			public ComputeShader GrassEffectGridShader;

			[Range(0f, 1f)]
			public float EmitterBendStrength;
		}

		[SerializeField]
		private Settings _settings;

		private GrassEffectGridPass _gridPass;

		private bool _isSupported;

		public static GrassEffectFeature Instance { get; private set; }

		public override void Create()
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

		private void ReleaseGridPass()
		{
		}
	}
}
