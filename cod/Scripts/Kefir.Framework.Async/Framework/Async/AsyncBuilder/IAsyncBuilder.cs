using System;
using System.Runtime.CompilerServices;

namespace Framework.Async.AsyncBuilder
{
	[NullableContext(1)]
	public interface IAsyncBuilder<out TTask, in TResult>
	{
		TTask Task { get; }

		void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine;

		void SetStateMachine(IAsyncStateMachine stateMachine);

		void SetException(Exception exception);

		void SetResult(TResult result);

		void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine;

		void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine;
	}
}
