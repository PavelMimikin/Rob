using System.Runtime.CompilerServices;

namespace Framework.Core.Queue
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	public interface IQueue<T> : IQueueWriter<T>, IQueueReader<T>
	{
	}
}
