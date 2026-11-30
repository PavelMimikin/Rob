namespace Tripolygon.UModelerX.Runtime
{
	public interface IArray
	{
		void Fill<T>(T[] array, T value);

		void Fill<T>(T[] array, T value, int startIndex, int count);
	}
}
