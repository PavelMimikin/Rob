namespace UnityEngine.Rendering;

public struct OcclusionCullingSettings(int viewInstanceID, OcclusionTest occlusionTest)
{
	public int viewInstanceID = 0;

	public OcclusionTest occlusionTest = OcclusionTest.None;

	public int instanceMultiplier = 0;
}
