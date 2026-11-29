using Unity.Collections;

namespace Utils.JobsUtility.ParallelWritersArrays;

public struct ParallelWriterArray1<T>(NativeList<T>.ParallelWriter parallelWriter0) : IParallelWritersArray<T> where T : struct
{
	[WriteOnly]
	public NativeList<T>.ParallelWriter ParallelWriter0 = default;

	public void AddNoResize(int id, T instance)
	{
	}
}
