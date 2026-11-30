using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Core.Queue
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ThreadSafeQueue<T> : IQueue<T>, IQueueWriter<T>, IQueueReader<T>
	{
		private readonly ConcurrentQueue<T> _items;

		public void Enqueue(T item)
		{
		}

		public bool TryDequeue([MaybeNullWhen(false)] out T item)
		{
			item = default(T);
			return false;
		}
	}
}
