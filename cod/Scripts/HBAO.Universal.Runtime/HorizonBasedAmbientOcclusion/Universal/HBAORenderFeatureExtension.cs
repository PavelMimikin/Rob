using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;

namespace HorizonBasedAmbientOcclusion.Universal
{
	public static class HBAORenderFeatureExtension
	{
		public class HBAOContextItem : ContextItem
		{
			public TextureHandle HBAOResult;

			public override void Reset()
			{
			}
		}

		public static RenderTextureFormat GetSSAOFormat()
		{
			return (RenderTextureFormat)0;
		}

		public static void UseSourceTextureIfNeeded(IUnsafeRenderGraphBuilder builder, TextureHandle sourceTexture, bool passUsesLitAO, bool passUsesColorBleeding, bool passShowDebug)
		{
		}

		public static void BlitFullscreenTriangleWithoutMainTex(CommandBuffer cmd, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties, bool clearDestination)
		{
		}

		public static void BlitWithSourceIfNeeded(CommandBuffer cmd, TextureHandle source, RenderTargetIdentifier destination, Material material, Mesh fullscreenTriangle, int passIndex, MaterialPropertyBlock properties, int mainTexPropertyID, bool useColorBleeding, bool showDebug)
		{
		}
	}
}
