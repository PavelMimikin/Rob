using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;

namespace Utils.SoftwareOcclusionCulling.Data
{
	public class OccludeesStaticGeometry
	{
		private readonly List<RendererOccludee> _occludeesRenderers;

		private readonly List<int> _renderersWithChangedState;

		private readonly bool[] _rendererStateChanged;

		public NativeArray<bool> RenderersVisible;

		public NativeArray<bool> RenderersShadowsVisible;

		public OccludeesStaticGeometry(List<RendererOccludee> occludeesRenderers)
		{
		}

		public void EnableRenderers(NativeList<int> renderersIds, bool enable)
		{
		}

		public void EnableShadows(NativeList<int> renderersIds, bool enable)
		{
		}

		public void ApplyRendererStateChanges()
		{
		}

		private void MarkRendererStateChanged(int index)
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}
