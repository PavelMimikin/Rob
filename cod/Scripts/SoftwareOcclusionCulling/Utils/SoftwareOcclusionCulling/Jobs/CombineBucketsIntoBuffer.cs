using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct CombineBucketsIntoBuffer : IJob
	{
		[ReadOnly]
		public int OcclusionBufferWidth;

		[ReadOnly]
		public int OcclusionBufferBucketWidth;

		[ReadOnly]
		public int OcclusionBufferBucketHeight;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket0;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket1;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket2;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket3;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket4;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket5;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket6;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket7;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket8;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket9;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket10;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket11;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket12;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket13;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket14;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket15;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket16;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket17;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket18;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket19;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket20;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket21;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket22;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket23;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket24;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket25;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket26;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket27;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket28;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket29;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket30;

		[ReadOnly]
		public NativeArray<float> OcclusionBufferBucket31;

		[WriteOnly]
		public NativeArray<float> OcclusionBuffer;

		public void Execute()
		{
		}

		private unsafe void CopyBucket([In][IsReadOnly] ref NativeArray<float> occlusionBufferBucket, byte* destination, int bucketOffsetX, int bucketOffsetY)
		{
		}
	}
}
