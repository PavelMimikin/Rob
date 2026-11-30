using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public struct RTHandleAllocInfo
	{
		public int slices
		{
			[IsReadOnly]
			get;
			set; }

		public GraphicsFormat format
		{
			[IsReadOnly]
			get;
			set; }

		public FilterMode filterMode
		{
			[IsReadOnly]
			get;
			set; }

		public TextureWrapMode wrapModeU
		{
			[IsReadOnly]
			get;
			set; }

		public TextureWrapMode wrapModeV
		{
			[IsReadOnly]
			get;
			set; }

		public TextureWrapMode wrapModeW
		{
			[IsReadOnly]
			get;
			set; }

		public TextureDimension dimension
		{
			[IsReadOnly]
			get;
			set; }

		public bool enableRandomWrite
		{
			[IsReadOnly]
			get;
			set; }

		public bool useMipMap
		{
			[IsReadOnly]
			get;
			set; }

		public bool autoGenerateMips
		{
			[IsReadOnly]
			get;
			set; }

		public bool isShadowMap
		{
			[IsReadOnly]
			get;
			set; }

		public int anisoLevel
		{
			[IsReadOnly]
			get;
			set; }

		public float mipMapBias
		{
			[IsReadOnly]
			get;
			set; }

		public MSAASamples msaaSamples
		{
			[IsReadOnly]
			get;
			set; }

		public bool bindTextureMS
		{
			[IsReadOnly]
			get;
			set; }

		public bool useDynamicScale
		{
			[IsReadOnly]
			get;
			set; }

		public bool useDynamicScaleExplicit
		{
			[IsReadOnly]
			get;
			set; }

		public RenderTextureMemoryless memoryless
		{
			[IsReadOnly]
			get;
			set; }

		public VRTextureUsage vrUsage
		{
			[IsReadOnly]
			get;
			set; }

		public bool enableShadingRate
		{
			[IsReadOnly]
			get;
			set; }

		public string name
		{
			[IsReadOnly]
			get;
			set; }

		public RTHandleAllocInfo(string name = "")
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			slices = 0;
			format = (GraphicsFormat)0;
			filterMode = (FilterMode)0;
			wrapModeU = (TextureWrapMode)0;
			wrapModeV = (TextureWrapMode)0;
			wrapModeW = (TextureWrapMode)0;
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
			this.name = null;
		}
	}
}
