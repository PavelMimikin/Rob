using Unity.Collections;

namespace Utils.JobsUtility.ParallelWritersArrays
{
	public struct ParallelWriterArray5<T> : IParallelWritersArray<T> where T : struct
	{
		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter0;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter1;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter2;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter3;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter4;

		public ParallelWriterArray5(NativeList<T>.ParallelWriter parallelWriter0, NativeList<T>.ParallelWriter parallelWriter1, NativeList<T>.ParallelWriter parallelWriter2, NativeList<T>.ParallelWriter parallelWriter3, NativeList<T>.ParallelWriter parallelWriter4)
		{
			ParallelWriter0 = default(NativeList<T>.ParallelWriter);
			ParallelWriter1 = default(NativeList<T>.ParallelWriter);
			ParallelWriter2 = default(NativeList<T>.ParallelWriter);
			ParallelWriter3 = default(NativeList<T>.ParallelWriter);
			ParallelWriter4 = default(NativeList<T>.ParallelWriter);
		}

		public void AddNoResize(int id, T instance)
		{
		}
	}
}
