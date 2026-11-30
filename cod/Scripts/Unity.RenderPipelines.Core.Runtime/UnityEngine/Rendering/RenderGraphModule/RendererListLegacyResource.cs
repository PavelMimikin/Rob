using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	internal struct RendererListLegacyResource
	{
		public RendererList rendererList;

		public bool isActive;

		internal RendererListLegacyResource([Optional][DefaultParameterValue(false)][In][IsReadOnly] ref bool active)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			rendererList = default(RendererList);
			isActive = false;
		}
	}
}
