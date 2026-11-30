using Unity.Collections;

namespace Utils.JobsUtility.ParallelWritersArrays
{
	public struct ParallelWriterArray4<T> : IParallelWritersArray<T> where T : struct
	{
		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter0;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter1;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter2;

		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter3;

		public ParallelWriterArray4(NativeList<T>.ParallelWriter parallelWriter0, NativeList<T>.ParallelWriter parallelWriter1, NativeList<T>.ParallelWriter parallelWriter2, NativeList<T>.ParallelWriter parallelWriter3)
		{
			ParallelWriter0 = default(NativeList<T>.ParallelWriter);
			ParallelWriter1 = default(NativeList<T>.ParallelWriter);
			ParallelWriter2 = default(NativeList<T>.ParallelWriter);
			ParallelWriter3 = default(NativeList<T>.ParallelWriter);
		}

		public void AddNoResize(int id, T instance)
		{
		}
	}
}
