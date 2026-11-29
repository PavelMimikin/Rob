using Unity.Jobs;

namespace UnityEngine.Rendering;

internal struct IndirectBufferContext(JobHandle cullingJobHandle)
{
	public enum BufferState
	{
		Pending,
		Zeroed,
		NoOcclusionTest,
		AllInstancesOcclusionTested,
		OccludedInstancesReTested
	}

	public JobHandle cullingJobHandle = default;

	public BufferState bufferState = BufferState.Pending;

	public int occluderVersion = 0;

	public int subviewMask = 0;

	public bool Matches(BufferState bufferState, int occluderVersion, int subviewMask)
	{
		return false;
	}
}
