namespace CommunityToolkit.HighPerformance.Helpers;

public interface IInAction<T> where T : notnull
{
	void Invoke(in T item);
}
