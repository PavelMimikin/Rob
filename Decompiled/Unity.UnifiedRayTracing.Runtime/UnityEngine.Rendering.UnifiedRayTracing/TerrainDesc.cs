namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct TerrainDesc(Terrain terrain)
{
	public Terrain terrain = null;

	public Matrix4x4 localToWorldMatrix = default;

	public uint mask = 0u;

	public uint renderingLayerMask = 0u;

	public uint materialID = 0u;

	public bool enableTriangleCulling = false;

	public bool frontTriangleCounterClockwise = false;
}
