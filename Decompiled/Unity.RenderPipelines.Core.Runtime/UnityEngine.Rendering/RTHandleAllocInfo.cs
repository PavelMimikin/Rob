using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering;

public struct RTHandleAllocInfo
{
	public int slices { get; set; } = 0;

	public GraphicsFormat format
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FilterMode filterMode
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public TextureWrapMode wrapModeU
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public TextureWrapMode wrapModeV
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public TextureWrapMode wrapModeW
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public TextureDimension dimension
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool enableRandomWrite { get; set; }

	public bool useMipMap { get; set; }

	public bool autoGenerateMips { get; set; }

	public bool isShadowMap { get; set; }

	public int anisoLevel { get; set; }

	public float mipMapBias { get; set; }

	public MSAASamples msaaSamples { get; set; }

	public bool bindTextureMS { get; set; }

	public bool useDynamicScale { get; set; }

	public bool useDynamicScaleExplicit { get; set; }

	public RenderTextureMemoryless memoryless
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public VRTextureUsage vrUsage
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool enableShadingRate { get; set; }

	public string name { get; set; }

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
