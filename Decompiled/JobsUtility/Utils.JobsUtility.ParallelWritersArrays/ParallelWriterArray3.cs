using Unity.Collections;

namespace Utils.JobsUtility.ParallelWritersArrays;

public struct ParallelWriterArray3<T>(NativeList<T>.ParallelWriter parallelWriter0, NativeList<T>.ParallelWriter parallelWriter1, NativeList<T>.ParallelWriter parallelWriter2) : IParallelWritersArray<T> where T : struct
{
	[WriteOnly]
	public NativeList<T>.ParallelWriter ParallelWriter0 = default;

	[WriteOnly]
	public NativeList<T>.ParallelWriter ParallelWriter1 = default;

	[WriteOnly]
	public NativeList<T>.ParallelWriter ParallelWriter2 = default;

	public void AddNoResize(int id, T instance)
	{
	}
}
