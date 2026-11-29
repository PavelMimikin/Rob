namespace CommunityToolkit.HighPerformance.Helpers;

public interface IRefAction<T> where T : notnull
{
	void Invoke(ref T item);
}
