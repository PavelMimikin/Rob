namespace UnityEngine.Rendering.UnifiedRayTracing;

public struct MeshInstanceDesc(Mesh mesh, int subMeshIndex = 0)
{
	public Mesh mesh = null;

	public int subMeshIndex = 0;

	public Matrix4x4 localToWorldMatrix = default;

	public uint mask = 0u;

	public uint instanceID = 0u;

	public bool enableTriangleCulling = false;

	public bool frontTriangleCounterClockwise = false;

	public bool opaqueGeometry = false;
}
