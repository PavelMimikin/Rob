using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering;

public struct OccluderParameters(int viewInstanceID)
{
	public int viewInstanceID = 0;

	public int subviewCount = 0;

	public TextureHandle depthTexture = default;

	public Vector2Int depthSize = default;

	public bool depthIsArray = false;
}
