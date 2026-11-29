using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct ResourceUnversionedData
{
	public readonly bool isImported = false;

	public bool isShared = false;

	public int tag = 0;

	public int lastUsePassID = 0;

	public int lastWritePassID = 0;

	public int firstUsePassID = 0;

	public bool memoryLess = false;

	public readonly int width = 0;

	public readonly int height = 0;

	public readonly int volumeDepth = 0;

	public readonly int msaaSamples = 0;

	public readonly GraphicsFormat graphicsFormat = (GraphicsFormat)0;

	public int latestVersionNumber = 0;

	public readonly bool clear = false;

	public readonly bool discard = false;

	public readonly bool bindMS = false;

	public TextureUVOriginSelection textureUVOrigin = TextureUVOriginSelection.BottomLeft;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetName(CompilerContextData ctx, in ResourceHandle h)
	{
		return null;
	}

	public ResourceUnversionedData(TextureResource rll, ref RenderTargetInfo info, ref TextureDesc desc, bool isResourceShared)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ResourceUnversionedData(IRenderGraphResource rll, ref BufferDesc _, bool isResourceShared)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ResourceUnversionedData(IRenderGraphResource rll, ref RayTracingAccelerationStructureDesc _, bool isResourceShared)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
	}

	public void InitializeNullResource()
	{
	}
}
