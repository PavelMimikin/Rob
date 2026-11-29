using System.Diagnostics.CodeAnalysis;

namespace Framework.Core.Queue;

public interface IQueueReader<T> where T : notnull
{
	bool TryDequeue([MaybeNullWhen(false)] out T item);
}
