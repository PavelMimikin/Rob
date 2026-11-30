using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.RenderGraphModule
{
	public struct TextureDesc
	{
		public TextureSizeMode sizeMode;

		public int width;

		public int height;

		public int slices;

		public Vector2 scale;

		public ScaleFunc func;

		public GraphicsFormat format;

		public FilterMode filterMode;

		public TextureWrapMode wrapMode;

		public TextureDimension dimension;

		public bool enableRandomWrite;

		public bool useMipMap;

		public bool autoGenerateMips;

		public bool isShadowMap;

		public int anisoLevel;

		public float mipMapBias;

		public MSAASamples msaaSamples;

		public bool bindTextureMS;

		public bool useDynamicScale;

		public bool useDynamicScaleExplicit;

		public RenderTextureMemoryless memoryless;

		public VRTextureUsage vrUsage;

		public bool enableShadingRate;

		public string name;

		public FastMemoryDesc fastMemoryDesc;

		public bool fallBackToBlackTexture;

		public bool disableFallBackToImportedTexture;

		public bool clearBuffer;

		public Color clearColor;

		public bool discardBuffer;

		public DepthBits depthBufferBits
		{
			get
			{
				return DepthBits.None;
			}
			set
			{
			}
		}

		public GraphicsFormat colorFormat
		{
			get
			{
				return (GraphicsFormat)0;
			}
			set
			{
			}
		}

		private void InitDefaultValues(bool dynamicResolution, bool xrReady)
		{
		}

		public TextureDesc(int width, int height, bool dynamicResolution = false, bool xrReady = false)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			sizeMode = TextureSizeMode.Explicit;
			this.width = 0;
			this.height = 0;
			slices = 0;
			scale = default(Vector2);
			func = null;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapMode = (TextureWrapMode)0;
			dimension = (TextureDimension)0;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			useDynamicScaleExplicit = false;
			memoryless = (RenderTextureMemoryless)0;
			vrUsage = (VRTextureUsage)0;
			enableShadingRate = false;
			name = null;
			fastMemoryDesc = default(FastMemoryDesc);
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor = default(Color);
			discardBuffer = false;
		}

		public TextureDesc(Vector2 scale, bool dynamicResolution = false, bool xrReady = false)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			sizeMode = TextureSizeMode.Explicit;
			width = 0;
			height = 0;
			slices = 0;
			this.scale = default(Vector2);
			func = null;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapMode = (TextureWrapMode)0;
			dimension = (TextureDimension)0;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			useDynamicScaleExplicit = false;
			memoryless = (RenderTextureMemoryless)0;
			vrUsage = (VRTextureUsage)0;
			enableShadingRate = false;
			name = null;
			fastMemoryDesc = default(FastMemoryDesc);
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor = default(Color);
			discardBuffer = false;
		}

		public TextureDesc(ScaleFunc func, bool dynamicResolution = false, bool xrReady = false)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			sizeMode = TextureSizeMode.Explicit;
			width = 0;
			height = 0;
			slices = 0;
			scale = default(Vector2);
			this.func = null;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapMode = (TextureWrapMode)0;
			dimension = (TextureDimension)0;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			useDynamicScaleExplicit = false;
			memoryless = (RenderTextureMemoryless)0;
			vrUsage = (VRTextureUsage)0;
			enableShadingRate = false;
			name = null;
			fastMemoryDesc = default(FastMemoryDesc);
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor = default(Color);
			discardBuffer = false;
		}

		public TextureDesc(TextureDesc input)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			sizeMode = TextureSizeMode.Explicit;
			width = 0;
			height = 0;
			slices = 0;
			scale = default(Vector2);
			func = null;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapMode = (TextureWrapMode)0;
			dimension = (TextureDimension)0;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			useDynamicScaleExplicit = false;
			memoryless = (RenderTextureMemoryless)0;
			vrUsage = (VRTextureUsage)0;
			enableShadingRate = false;
			name = null;
			fastMemoryDesc = default(FastMemoryDesc);
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor = default(Color);
			discardBuffer = false;
		}

		public TextureDesc(RenderTextureDescriptor input)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			sizeMode = TextureSizeMode.Explicit;
			width = 0;
			height = 0;
			slices = 0;
			scale = default(Vector2);
			func = null;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapMode = (TextureWrapMode)0;
			dimension = (TextureDimension)0;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			useDynamicScaleExplicit = false;
			memoryless = (RenderTextureMemoryless)0;
			vrUsage = (VRTextureUsage)0;
			enableShadingRate = false;
			name = null;
			fastMemoryDesc = default(FastMemoryDesc);
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor = default(Color);
			discardBuffer = false;
		}

		public TextureDesc(RenderTexture input)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			sizeMode = TextureSizeMode.Explicit;
			width = 0;
			height = 0;
			slices = 0;
			scale = default(Vector2);
			func = null;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapMode = (TextureWrapMode)0;
			dimension = (TextureDimension)0;
			enableRandomWrite = false;
			useMipMap = false;
			autoGenerateMips = false;
			isShadowMap = false;
			anisoLevel = 0;
			mipMapBias = 0f;
			msaaSamples = (MSAASamples)0;
			bindTextureMS = false;
			useDynamicScale = false;
			useDynamicScaleExplicit = false;
			memoryless = (RenderTextureMemoryless)0;
			vrUsage = (VRTextureUsage)0;
			enableShadingRate = false;
			name = null;
			fastMemoryDesc = default(FastMemoryDesc);
			fallBackToBlackTexture = false;
			disableFallBackToImportedTexture = false;
			clearBuffer = false;
			clearColor = default(Color);
			discardBuffer = false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public Vector2Int CalculateFinalDimensions()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}
	}
}
