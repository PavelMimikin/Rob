using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct SortOccludersTriangleFrontToBack : IJob
	{
		public NativeList<OccluderTriangleRasterizationData> OccludersTriangleRasterizationDatasBucket;

		public void Execute()
		{
		}
	}
}
