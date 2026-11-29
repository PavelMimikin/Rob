namespace Framework.Core.Queue;

public interface IQueueWriter<in T> where T : notnull
{
	void Enqueue(T item);
}
