using UnityEngine.Rendering.Universal;

namespace Utils.Builder.Content.Water.Scripts.FFT.RendererFeature
{
	public class WaterFFTRendererFeature : ScriptableRendererFeature
	{
		private WaterFFTPass _waterFFTPass;

		private WaterFFTModuleSettings _settings;

		public override void Create()
		{
		}

		public void InitializeWaterFFT(WaterFFTModuleSettings settings)
		{
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
		}

		public void DisposeWaterFFT()
		{
		}
	}
}
