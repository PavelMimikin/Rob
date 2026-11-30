using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal.Internal
{
	public class ColorGradingLutPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal UniversalCameraData cameraData;

			internal UniversalPostProcessingData postProcessingData;

			internal Material lutBuilderLdr;

			internal Material lutBuilderHdr;

			internal bool allowColorGradingACESHDR;

			internal TextureHandle internalLut;
		}

		private static class ShaderConstants
		{
			public static readonly int _Lut_Params;

			public static readonly int _ColorBalance;

			public static readonly int _ColorFilter;

			public static readonly int _ChannelMixerRed;

			public static readonly int _ChannelMixerGreen;

			public static readonly int _ChannelMixerBlue;

			public static readonly int _HueSatCon;

			public static readonly int _Lift;

			public static readonly int _Gamma;

			public static readonly int _Gain;

			public static readonly int _Shadows;

			public static readonly int _Midtones;

			public static readonly int _Highlights;

			public static readonly int _ShaHiLimits;

			public static readonly int _SplitShadows;

			public static readonly int _SplitHighlights;

			public static readonly int _CurveMaster;

			public static readonly int _CurveRed;

			public static readonly int _CurveGreen;

			public static readonly int _CurveBlue;

			public static readonly int _CurveHueVsHue;

			public static readonly int _CurveHueVsSat;

			public static readonly int _CurveLumVsSat;

			public static readonly int _CurveSatVsSat;
		}

		private readonly Material m_LutBuilderLdr;

		private readonly Material m_LutBuilderHdr;

		internal readonly GraphicsFormat m_HdrLutFormat;

		internal readonly GraphicsFormat m_LdrLutFormat;

		private bool m_AllowColorGradingACESHDR;

		[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public ColorGradingLutPass(RenderPassEvent evt, PostProcessData data)
		{
		}

		public void Setup([In][IsReadOnly] ref RTHandle internalLut)
		{
		}

		public void ConfigureDescriptor([In][IsReadOnly] ref PostProcessingData postProcessingData, out RenderTextureDescriptor descriptor, out FilterMode filterMode)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			descriptor = default(RenderTextureDescriptor);
			filterMode = default(FilterMode);
		}

		public void ConfigureDescriptor([In][IsReadOnly] ref UniversalPostProcessingData postProcessingData, out RenderTextureDescriptor descriptor, out FilterMode filterMode)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			descriptor = default(RenderTextureDescriptor);
			filterMode = default(FilterMode);
		}

		private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RTHandle internalLutTarget)
		{
		}

		internal void Render(RenderGraph renderGraph, ContextContainer frameData, out TextureHandle internalColorLut)
		{
			internalColorLut = default(TextureHandle);
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		public void Cleanup()
		{
		}
	}
}
