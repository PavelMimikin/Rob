using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[DebuggerDisplay("RendererList ({handle})")]
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	public struct RendererListHandle
	{
		internal RendererListHandleType type;

		private bool m_IsValid;

		internal int handle
		{
			[IsReadOnly]
			get;
			private set; }

		internal RendererListHandle(int handle, RendererListHandleType type = RendererListHandleType.Renderers)
		{
			this.type = RendererListHandleType.Renderers;
			m_IsValid = false;
			this.handle = 0;
		}

		public static implicit operator int(RendererListHandle handle)
		{
			return 0;
		}

		public static implicit operator RendererList(RendererListHandle rendererList)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RendererList);
		}

		public bool IsValid()
		{
			return false;
		}
	}
}
