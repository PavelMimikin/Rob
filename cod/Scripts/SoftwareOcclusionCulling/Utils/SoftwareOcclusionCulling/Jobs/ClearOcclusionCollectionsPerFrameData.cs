using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct ClearOcclusionCollectionsPerFrameData : IJob
	{
		[ReadOnly]
		public float FarClipPlane;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket0;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket1;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket2;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket3;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket4;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket5;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket6;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket7;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket8;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket9;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket10;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket11;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket12;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket13;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket14;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket15;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket16;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket17;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket18;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket19;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket20;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket21;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket22;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket23;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket24;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket25;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket26;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket27;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket28;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket29;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket30;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferBucket31;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket0;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket1;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket2;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket3;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket4;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket5;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket6;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket7;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket8;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket9;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket10;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket11;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket12;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket13;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket14;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket15;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket16;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket17;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket18;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket19;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket20;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket21;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket22;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket23;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket24;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket25;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket26;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket27;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket28;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket29;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket30;

		[WriteOnly]
		public NativeArray<int> OcclusionBufferMaskBucket31;

		public void Execute()
		{
		}
	}
}
