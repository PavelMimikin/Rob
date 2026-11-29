using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Core.Queue;

public class ThreadSafeQueue<T> : IQueue<T>, IQueueWriter<T>, IQueueReader<T> where T : notnull
{
	private readonly ConcurrentQueue<T> _items;

	public void Enqueue(T item)
	{
	}

	public bool TryDequeue([MaybeNullWhen(false)] out T item)
	{
		item = default;
		return false;
	}
}
