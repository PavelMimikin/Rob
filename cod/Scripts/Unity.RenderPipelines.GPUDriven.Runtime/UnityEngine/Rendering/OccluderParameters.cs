using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering
{
	public struct OccluderParameters
	{
		public int viewInstanceID;

		public int subviewCount;

		public TextureHandle depthTexture;

		public Vector2Int depthSize;

		public bool depthIsArray;

		public OccluderParameters(int viewInstanceID)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			this.viewInstanceID = 0;
			subviewCount = 0;
			depthTexture = default(TextureHandle);
			depthSize = default(Vector2Int);
			depthIsArray = false;
		}
	}
}
