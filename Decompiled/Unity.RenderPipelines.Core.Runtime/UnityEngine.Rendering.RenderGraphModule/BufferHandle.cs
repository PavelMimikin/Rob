using System.Diagnostics;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("Buffer ({handle.index})")]
[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public readonly struct BufferHandle
{
	private static BufferHandle s_NullHandle;

	internal readonly ResourceHandle handle = default;

	public static BufferHandle nullHandle => default;

	internal BufferHandle(in ResourceHandle h)
	{
	}

	internal BufferHandle(int handle, bool shared = false)
	{
	}

	public static implicit operator GraphicsBuffer(BufferHandle buffer)
	{
		return null;
	}

	public bool IsValid()
	{
		return false;
	}
}
