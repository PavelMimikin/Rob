using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering
{
	public class BaseCommandBuffer
	{
		protected internal CommandBuffer m_WrappedCommandBuffer;

		internal RenderGraphPass m_ExecutingPass;

		public string name
		{
			get
			{
				return null;
			}
		}

		public int sizeInBytes
		{
			get
			{
				return 0;
			}
		}

		internal BaseCommandBuffer(CommandBuffer wrapped, RenderGraphPass executingPass, bool isAsync)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		protected internal void ThrowIfGlobalStateNotAllowed()
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		protected internal void ThrowIfRasterNotAllowed()
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		protected internal void ValidateTextureHandle([In][IsReadOnly] ref TextureHandle h)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		protected internal void ValidateTextureHandleRead([In][IsReadOnly] ref TextureHandle h)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		protected internal void ValidateTextureHandleWrite([In][IsReadOnly] ref TextureHandle h)
		{
		}
	}
}
