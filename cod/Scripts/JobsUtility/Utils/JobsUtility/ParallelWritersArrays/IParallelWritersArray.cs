namespace Utils.JobsUtility.ParallelWritersArrays
{
	public interface IParallelWritersArray<in T> where T : struct
	{
		void AddNoResize(int id, T instance);
	}
}
