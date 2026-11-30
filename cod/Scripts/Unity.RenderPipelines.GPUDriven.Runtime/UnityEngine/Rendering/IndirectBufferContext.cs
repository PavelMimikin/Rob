using Unity.Jobs;

namespace UnityEngine.Rendering
{
	internal struct IndirectBufferContext
	{
		public enum BufferState
		{
			Pending = 0,
			Zeroed = 1,
			NoOcclusionTest = 2,
			AllInstancesOcclusionTested = 3,
			OccludedInstancesReTested = 4
		}

		public JobHandle cullingJobHandle;

		public BufferState bufferState;

		public int occluderVersion;

		public int subviewMask;

		public IndirectBufferContext(JobHandle cullingJobHandle)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			this.cullingJobHandle = default(JobHandle);
			bufferState = BufferState.Pending;
			occluderVersion = 0;
			subviewMask = 0;
		}

		public bool Matches(BufferState bufferState, int occluderVersion, int subviewMask)
		{
			return false;
		}
	}
}
