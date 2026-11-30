using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.UIBlur
{
	public class UIBlurRenderPass : ScriptableRenderPass
	{
		private class PassData
		{
			public Material Material;

			public int Passes;

			public TextureHandle ActiveColorTexture;

			public TextureHandle[] BlurredTextures;
		}

		private const string _uiBlurTextureName = "UIBlurRenderPassTexture";

		private static readonly int _blurredTextureId;

		private static readonly int _blurOffset;

		private readonly UIBlurRenderFeature.Settings _settings;

		private readonly Material _material;

		private TextureHandle[] _blurredTexturesArray;

		private string[] _uiBlurTextureNames;

		public UIBlurRenderPass(UIBlurRenderFeature.Settings settings, Material material)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		private void EnsureTextureArray()
		{
		}

		private static void ExecutePass(PassData data, UnsafeGraphContext context)
		{
		}
	}
}
