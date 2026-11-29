using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.Util;

public static class RenderGraphUtils
{
	private class CopyPassData
	{
		public bool isMSAA;

		public bool force2DForXR;
	}

	public enum BlitFilterMode
	{
		ClampNearest,
		ClampBilinear
	}

	private class BlitPassData
	{
		public TextureHandle source;

		public TextureHandle destination;

		public Vector2 scale;

		public Vector2 offset;

		public int sourceSlice;

		public int destinationSlice;

		public int numSlices;

		public int sourceMip;

		public int destinationMip;

		public int numMips;

		public BlitFilterMode filterMode;

		public bool isXR;

		public bool isDepth;
	}

	public enum FullScreenGeometryType
	{
		Mesh,
		ProceduralTriangle,
		ProceduralQuad
	}

	public struct BlitMaterialParameters
	{
		private static readonly int blitTextureProperty;

		private static readonly int blitSliceProperty;

		private static readonly int blitMipProperty;

		private static readonly int blitScaleBias;

		public TextureHandle source = default;

		public TextureHandle destination = default;

		public Vector2 scale = default;

		public Vector2 offset = default;

		public int sourceSlice = 0;

		public int destinationSlice = 0;

		public int numSlices = 0;

		public int sourceMip = 0;

		public int destinationMip = 0;

		public int numMips = 0;

		public Material material = null;

		public int shaderPass = 0;

		public MaterialPropertyBlock propertyBlock = null;

		public int sourceTexturePropertyID = 0;

		public int sourceSlicePropertyID = 0;

		public int sourceMipPropertyID = 0;

		public int scaleBiasPropertyID = 0;

		public FullScreenGeometryType geometry = FullScreenGeometryType.Mesh;

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		}

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		}

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass, MaterialPropertyBlock mpb, int destinationSlice, int destinationMip, int numSlices = -1, int numMips = 1, int sourceSlice = -1, int sourceMip = -1, FullScreenGeometryType geometry = FullScreenGeometryType.Mesh, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		}

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass, MaterialPropertyBlock mpb, int destinationSlice, int destinationMip, int numSlices = -1, int numMips = 1, int sourceSlice = -1, int sourceMip = -1, FullScreenGeometryType geometry = FullScreenGeometryType.Mesh, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1, int scaleBiasPropertyID = -1)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		}

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass, MaterialPropertyBlock mpb, FullScreenGeometryType geometry = FullScreenGeometryType.Mesh, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		}

		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass, MaterialPropertyBlock mpb, FullScreenGeometryType geometry = FullScreenGeometryType.Mesh, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1, int scaleBiasPropertyID = -1)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		}
	}

	private class BlitMaterialPassData
	{
		public int sourceTexturePropertyID;

		public TextureHandle source;

		public TextureHandle destination;

		public Vector2 scale;

		public Vector2 offset;

		public Material material;

		public int shaderPass;

		public MaterialPropertyBlock propertyBlock;

		public int sourceSlice;

		public int destinationSlice;

		public int numSlices;

		public int sourceMip;

		public int destinationMip;

		public int numMips;

		public FullScreenGeometryType geometry;

		public int sourceSlicePropertyID;

		public int sourceMipPropertyID;

		public int scaleBiasPropertyID;

		public bool isXR;
	}

	private static MaterialPropertyBlock s_PropertyBlock;

	private static Vector4 s_BlitScaleBias;

	public static bool CanAddCopyPassMSAA()
	{
		return false;
	}

	public static bool CanAddCopyPassMSAA(in TextureDesc sourceDesc)
	{
		return false;
	}

	public static bool CanAddCopyPassMSAA(bool bindTextureMS)
	{
		return false;
	}

	internal static bool IsFramebufferFetchEmulationSupportedOnCurrentPlatform()
	{
		return false;
	}

	internal static bool IsFramebufferFetchEmulationMSAASupportedOnCurrentPlatform()
	{
		return false;
	}

	public static bool IsFramebufferFetchSupportedOnCurrentPlatform(this RenderGraph graph, in TextureHandle tex)
	{
		return false;
	}

	public static bool CanAddCopyPass(this RenderGraph graph, TextureHandle source, TextureHandle destination)
	{
		return false;
	}

	public static IBaseRenderGraphBuilder AddCopyPass(this RenderGraph graph, TextureHandle source, TextureHandle destination, string passName = "Copy Pass Utility", bool returnBuilder = false, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		return null;
	}

	public static void AddCopyPass(this RenderGraph graph, TextureHandle source, TextureHandle destination, int sourceSlice, int destinationSlice = 0, int sourceMip = 0, int destinationMip = 0, string passName = "Copy Pass Utility", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
	}

	private static void CopyRenderFunc(CopyPassData data, RasterGraphContext rgContext)
	{
	}

	internal static bool IsTextureXR(ref RenderTargetInfo destDesc, int sourceSlice, int destinationSlice, int numSlices, int numMips)
	{
		return false;
	}

	public static IBaseRenderGraphBuilder AddBlitPass(this RenderGraph graph, TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, int sourceSlice = 0, int destinationSlice = 0, int numSlices = -1, int sourceMip = 0, int destinationMip = 0, int numMips = 1, BlitFilterMode filterMode = BlitFilterMode.ClampBilinear, string passName = "Blit Pass Utility", bool returnBuilder = false, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		return null;
	}

	private static void BlitRenderFunc(BlitPassData data, UnsafeGraphContext context)
	{
	}

	public static IBaseRenderGraphBuilder AddBlitPass(this RenderGraph graph, BlitMaterialParameters blitParameters, string passName = "Blit Pass Utility w. Material", bool returnBuilder = false, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		return null;
	}

	private static void BlitMaterialRenderFunc(BlitMaterialPassData data, UnsafeGraphContext context)
	{
	}
}
