using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	internal struct RendererListResource
	{
		public RendererListParams desc;

		public RendererList rendererList;

		internal RendererListResource([In][IsReadOnly] ref RendererListParams desc)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			this.desc = default(RendererListParams);
			rendererList = default(RendererList);
		}
	}
}
