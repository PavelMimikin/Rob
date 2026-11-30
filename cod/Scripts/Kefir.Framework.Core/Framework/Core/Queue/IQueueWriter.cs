using System.Runtime.CompilerServices;

namespace Framework.Core.Queue
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IQueueWriter<in T>
	{
		void Enqueue(T item);
	}
}
