namespace Tripolygon.UModelerX.Runtime
{
	public interface IExtraPool<T> where T : struct
	{
		T Get(int id);

		void UpdateElement(EdElemHeader header, T data);
	}
}
