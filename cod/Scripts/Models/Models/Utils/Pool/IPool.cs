namespace Models.Utils.Pool
{
	public interface IPool<T>
	{
		T Get();

		void Release(T item);
	}
}
