using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public class RTHandleSystem : IDisposable
	{
		internal enum ResizeMode
		{
			Auto = 0,
			OnDemand = 1
		}

		private bool m_HardwareDynamicResRequested;

		private HashSet<RTHandle> m_AutoSizedRTs;

		private RTHandle[] m_AutoSizedRTsArray;

		private HashSet<RTHandle> m_ResizeOnDemandRTs;

		private RTHandleProperties m_RTHandleProperties;

		private int m_MaxWidths;

		private int m_MaxHeights;

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				return default(RTHandleProperties);
			}
		}

		public void Dispose()
		{
		}

		public void Initialize(int width, int height)
		{
		}

		[Obsolete("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead. #from(2023.3)")]
		public void Initialize(int width, int height, bool useLegacyDynamicResControl = false)
		{
		}

		public void Release(RTHandle rth)
		{
		}

		internal void Remove(RTHandle rth)
		{
		}

		public void ResetReferenceSize(int width, int height)
		{
		}

		public void SetReferenceSize(int width, int height)
		{
		}

		public void SetReferenceSize(int width, int height, bool reset)
		{
		}

		internal Vector2 CalculateRatioAgainstMaxSize([In][IsReadOnly] ref Vector2Int viewportSize)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes)
		{
		}

		internal void SwitchResizeMode(RTHandle rth, ResizeMode mode)
		{
		}

		private void DemandResize(RTHandle rth)
		{
		}

		public int GetMaxWidth()
		{
			return 0;
		}

		public int GetMaxHeight()
		{
			return 0;
		}

		private void Dispose(bool disposing)
		{
		}

		private void Resize(int width, int height, bool sizeChanged)
		{
		}

		public RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(int width, int height, GraphicsFormat format, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = (TextureWrapMode)0, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(int width, int height, GraphicsFormat format, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = (TextureWrapMode)0, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		private RenderTexture CreateRenderTexture(int width, int height, GraphicsFormat format, int slices, FilterMode filterMode, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, bool useDynamicScaleExplicit, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, bool enableShadingRate, string name)
		{
			return null;
		}

		public RTHandle Alloc(int width, int height, RTHandleAllocInfo info)
		{
			return null;
		}

		public Vector2Int CalculateDimensions(Vector2 scaleFactor)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		private static Vector2Int CalculateDimensions(Vector2 scaleFactor, Vector2Int size)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public RTHandle Alloc(Vector2 scaleFactor, GraphicsFormat format, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(Vector2 scaleFactor, RTHandleAllocInfo info)
		{
			return null;
		}

		public Vector2Int CalculateDimensions(ScaleFunc scaleFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, GraphicsFormat colorFormat = (GraphicsFormat)4, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(ScaleFunc scaleFunc, GraphicsFormat format, int slices = 1, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, TextureDimension dimension = (TextureDimension)2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = (RenderTextureMemoryless)0, VRTextureUsage vrUsage = (VRTextureUsage)0, string name = "")
		{
			return null;
		}

		public RTHandle Alloc(ScaleFunc scaleFunc, RTHandleAllocInfo info)
		{
			return null;
		}

		internal RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, GraphicsFormat format, FilterMode filterMode, TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, bool useDynamicScaleExplicit, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, bool enableShadingRate, string name)
		{
			return null;
		}

		internal RTHandle AllocAutoSizedRenderTexture(int width, int height, RTHandleAllocInfo info)
		{
			return null;
		}

		public RTHandle Alloc(RenderTexture texture, bool transferOwnership = false)
		{
			return null;
		}

		public RTHandle Alloc(Texture texture)
		{
			return null;
		}

		public RTHandle Alloc(RenderTargetIdentifier texture)
		{
			return null;
		}

		public RTHandle Alloc(RenderTargetIdentifier texture, string name)
		{
			return null;
		}

		private static RTHandle Alloc(RTHandle tex)
		{
			return null;
		}

		internal string DumpRTInfo()
		{
			return null;
		}

		private GraphicsFormat GetStencilFormat(GraphicsFormat depthStencilFormat)
		{
			return (GraphicsFormat)0;
		}
	}
}
