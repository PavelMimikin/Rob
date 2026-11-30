using Unity.Collections;

namespace Utils.JobsUtility.ParallelWritersArrays
{
	public struct ParallelWriterArray2<T> : IParallelWritersArray<T> where T : struct
	{
		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter0;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter1;

		public ParallelWriterArray2(NativeList<T>.ParallelWriter parallelWriter0, NativeList<T>.ParallelWriter parallelWriter1)
		{
			ParallelWriter0 = default(NativeList<T>.ParallelWriter);
			ParallelWriter1 = default(NativeList<T>.ParallelWriter);
		}

		public void AddNoResize(int id, T instance)
		{
		}
	}
}
