using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Utils.Builder.Content.Water.Scripts.FFT.RendererFeature
{
	public class WaterFFTPass : ScriptableRenderPass, IDisposable
	{
		private class InitialSpectrumWaterFFTPassData
		{
			public BufferHandle SpectrumBuffer;

			public ComputeShader InitialSpectrumShader;

			public int InitialSpectrumKernel;

			public int ConjugateSpectrumKernel;

			public TextureHandle InitialSpectrumTextureHandle;

			public TextureHandle WavesDataTextureHandle;

			public TextureHandle WaterFFTInitializationBufferTextureHandle;

			public WaterFFTModuleSettings Settings;

			public WaterFFTRuntimeData RuntimeData;

			public Vector4 CutoffsLow;

			public Vector4 CutoffsHigh;
		}

		private class WaterFFTPassData
		{
			public ComputeShader TimeDependentSpectrumShader;

			public ComputeShader FFTShader;

			public int CalculateAmplitudesKernel;

			public int FFTKernel;

			public int PostProcessKernel;

			public TextureHandle FFTInOutTextureHandle;

			public TextureHandle InitialSpectrumTextureHandle;

			public TextureHandle WavesDataTextureHandle;

			public TextureDesc FFTInOutTextureDesc;

			public WaterFFTModuleSettings Settings;

			public int[] SupportedSizes;

			public string[] SizeKeywords;

			public WaterFFTRuntimeData RuntimeData;
		}

		private class GenerateWaterFFTMipMapsPassData
		{
			public TextureHandle FFTInOutTextureHandle;
		}

		private readonly int[] _supportedSizes;

		private ComputeShader _initialSpectrumShader;

		private ComputeShader _timeDependentSpectrumShader;

		private ComputeShader _fftShader;

		private int _initialSpectrumKernel;

		private int _conjugateSpectrumKernel;

		private int _calculateAmplitudesKernel;

		private int _fftKernel;

		private int _postProcessKernel;

		private bool _spectrumIsInitialized;

		private string[] _sizeKeywords;

		private WaterFFTModuleSettings _settings;

		private WaterFFTSpectrumParams[] _spectrum;

		private GraphicsBuffer _spectrumBuffer;

		private WaterFFTRuntimeData _runtimeData;

		private RTHandle _initialSpectrumRTHandle;

		private RTHandle _wavesDataRTHandle;

		public void InitializeWaterFFT(WaterFFTModuleSettings settings)
		{
		}

		public void Dispose()
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private static void ExecuteInitialSpectrumPass(InitialSpectrumWaterFFTPassData data, ComputeGraphContext context)
		{
		}

		private static void ExecuteWaterFFTPass(WaterFFTPassData data, ComputeGraphContext context)
		{
		}

		private static void ExecuteMipMapsPass(GenerateWaterFFTMipMapsPassData data, UnsafeGraphContext context)
		{
		}

		private static void DoFFT(ComputeCommandBuffer cmd, ComputeShader computeShader, TextureHandle textureHandle, TextureDesc textureDesc, bool inverse, bool scale, bool permute, int[] supportedSizes, string[] sizeKeywords, int fftKernel, int postProcessKernel)
		{
		}

		private static void SetSizeKeywords(ComputeCommandBuffer cmd, int size, int[] supportedSizes, string[] sizeKeywords)
		{
		}
	}
}
