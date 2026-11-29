using System.Diagnostics;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RendererList ({handle})")]
[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public struct RendererListHandle
{
	internal RendererListHandleType type = RendererListHandleType.Renderers;

	private bool m_IsValid = false;

	internal int handle { get; private set; } = 0;

	internal RendererListHandle(int handle, RendererListHandleType type = RendererListHandleType.Renderers)
	{
	}

	public static implicit operator int(RendererListHandle handle)
	{
		return 0;
	}

	public static implicit operator RendererList(RendererListHandle rendererList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public bool IsValid()
	{
		return false;
	}
}
