using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[IsReadOnly]
	[DebuggerDisplay("Buffer ({handle.index})")]
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	public struct BufferHandle
	{
		private static BufferHandle s_NullHandle;

		internal readonly ResourceHandle handle;

		public static BufferHandle nullHandle
		{
			get
			{
				return default(BufferHandle);
			}
		}

		internal BufferHandle([In][IsReadOnly] ref ResourceHandle h)
		{
			handle = default(ResourceHandle);
		}

		internal BufferHandle(int handle, bool shared = false)
		{
			this.handle = default(ResourceHandle);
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
}
