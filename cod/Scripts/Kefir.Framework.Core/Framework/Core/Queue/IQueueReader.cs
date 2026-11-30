using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Core.Queue
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IQueueReader<T>
	{
		bool TryDequeue([MaybeNullWhen(false)] out T item);
	}
}
