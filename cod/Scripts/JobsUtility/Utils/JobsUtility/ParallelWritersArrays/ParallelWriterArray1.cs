using Unity.Collections;

namespace Utils.JobsUtility.ParallelWritersArrays
{
	public struct ParallelWriterArray1<T> : IParallelWritersArray<T> where T : struct
	{
		[WriteOnly]
		public NativeList<T>.ParallelWriter ParallelWriter0;

		public ParallelWriterArray1(NativeList<T>.ParallelWriter parallelWriter0)
		{
			ParallelWriter0 = default(NativeList<T>.ParallelWriter);
		}

		public void AddNoResize(int id, T instance)
		{
		}
	}
}
