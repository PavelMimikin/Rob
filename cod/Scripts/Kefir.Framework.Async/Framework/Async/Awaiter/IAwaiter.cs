using System.Runtime.CompilerServices;
using Framework.Async.AsyncBuilder;

namespace Framework.Async.Awaiter
{
	[NullableContext(1)]
	[AsyncMethodBuilder(typeof(AsyncBuilder<>))]
	public interface IAwaiter<out T> : INotifyCompletion
	{
		bool IsCompleted { get; }

		T GetResult();

		IAwaiter<T> GetAwaiter();
	}
}
