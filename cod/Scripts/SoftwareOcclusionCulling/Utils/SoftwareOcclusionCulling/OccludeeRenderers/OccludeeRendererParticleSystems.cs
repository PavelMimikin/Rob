using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers
{
	public class OccludeeRendererParticleSystems : OccludeeRendererBase
	{
		private readonly OccludeesParticleSystems _occludeesParticleSystems;

		private readonly Bounds[] _occludeeBounds;

		public OccludeeRendererParticleSystems(SoftwareOcclusionCullingData data)
		{
		}

		public override void ChangeRenderersVisibility()
		{
		}

		public override void RecalculateBoundsAndOBBsIfObjectsMoved()
		{
		}

		protected override NativeArray<bool> GetRenderersVisible()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<bool>);
		}

		public override void Dispose(JobHandle jobHandle)
		{
		}
	}
}
