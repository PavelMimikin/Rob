using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public static class RTHandles
	{
		private static RTHandleSystem s_DefaultInstance;

		public static int maxWidth
		{
			get
			{
				return 0;
			}
		}

		public static int maxHeight
		{
			get
			{
				return 0;
			}
		}

		public static RTHandleProperties rtHandleProperties
		{
			get
			{
				return default(RTHandleProperties);
			}
		}

		public static Vector2Int CalculateDimensions(Vector2 scaleFactor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public static Vector2Int CalculateDimensions(ScaleFunc scaleFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public static RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(int width, int height, GraphicsFormat format, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = (TextureWrapMode)0, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(int width, int height, RTHandleAllocInfo info)
		{
			return null;
		}

		public static RTHandle Alloc([In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static GraphicsFormat GetFormat(GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat)
		{
			return (GraphicsFormat)0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static RTHandleAllocInfo GetRTHandleAllocInfo([In][IsReadOnly] ref RenderTextureDescriptor desc, FilterMode filterMode, TextureWrapMode wrapMode, int anisoLevel, float mipMapBias, string name)
		{
			return default(RTHandleAllocInfo);
		}

		public static RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(Vector2 scaleFactor, GraphicsFormat format, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(Vector2 scaleFactor, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(Vector2 scaleFactor, RTHandleAllocInfo info)
		{
			return null;
		}

		public static RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(ScaleFunc scaleFunc, GraphicsFormat format, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(ScaleFunc scaleFunc, [In][IsReadOnly] ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			return null;
		}

		public static RTHandle Alloc(ScaleFunc scaleFunc, RTHandleAllocInfo info)
		{
			return null;
		}

		public static RTHandle Alloc(Texture tex)
		{
			return null;
		}

		public static RTHandle Alloc(RenderTexture tex, bool transferOwnership = false)
		{
			return null;
		}

		public static RTHandle Alloc(RenderTargetIdentifier tex)
		{
			return null;
		}

		public static RTHandle Alloc(RenderTargetIdentifier tex, string name)
		{
			return null;
		}

		private static RTHandle Alloc(RTHandle tex)
		{
			return null;
		}

		public static void Initialize(int width, int height)
		{
		}

		[Obsolete("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead. #from(2023.3)")]
		public static void Initialize(int width, int height, bool useLegacyDynamicResControl = false)
		{
		}

		public static void Release(RTHandle rth)
		{
		}

		public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested)
		{
		}

		public static void SetReferenceSize(int width, int height)
		{
		}

		public static void ResetReferenceSize(int width, int height)
		{
		}

		public static Vector2 CalculateRatioAgainstMaxSize(int width, int height)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
