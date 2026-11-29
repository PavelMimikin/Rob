namespace UnityEngine.Rendering;

public struct OccluderSubviewUpdate(int subviewIndex)
{
	public int subviewIndex = 0;

	public int depthSliceIndex = 0;

	public Vector2Int depthOffset = default;

	public Matrix4x4 viewMatrix = default;

	public Matrix4x4 invViewMatrix = default;

	public Matrix4x4 gpuProjMatrix = default;

	public Vector3 viewOffsetWorldSpace = default;
}
