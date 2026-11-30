using Unity.Collections;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers
{
	public class OccludeeRendererStaticGeometry : OccludeeRendererBase
	{
		private OccludeesStaticGeometry _occludeesStaticGeometry;

		public OccludeeRendererStaticGeometry(SoftwareOcclusionCullingData data, OccludeesStaticGeometry occludeesStaticGeometry)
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
	}
}
