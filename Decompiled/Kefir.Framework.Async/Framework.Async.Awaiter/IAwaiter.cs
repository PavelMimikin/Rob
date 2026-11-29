using System.Runtime.CompilerServices;
using Framework.Async.AsyncBuilder;

namespace Framework.Async.Awaiter;

[AsyncMethodBuilder(typeof(AsyncBuilder<>))]
public interface IAwaiter<out T> : INotifyCompletion where T : notnull
{
	bool IsCompleted { get; }

	T GetResult();

	IAwaiter<T> GetAwaiter();
}
