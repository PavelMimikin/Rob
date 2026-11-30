using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree.Jobs
{
	public struct WaterQuadTreeNodeRenderData
	{
		public byte Type;

		public Matrix4x4 TRS;

		public WaterQuadTreeNodeRenderData(byte type, Matrix4x4 trs)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			Type = 0;
			TRS = default(Matrix4x4);
		}
	}
}
