using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree.Jobs;

public struct WaterQuadTreeNodeRenderData(byte type, Matrix4x4 trs)
{
	public byte Type = 0;

	public Matrix4x4 TRS = default;
}
