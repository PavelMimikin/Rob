using System;
using System.Runtime.CompilerServices;

namespace Framework.Async.AsyncBuilder;

public interface IAsyncBuilder<out TTask, in TResult> where TTask : notnull where TResult : notnull
{
	TTask Task { get; }

	void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : notnull, IAsyncStateMachine;

	void SetStateMachine(IAsyncStateMachine stateMachine);

	void SetException(Exception exception);

	void SetResult(TResult result);

	void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : notnull, INotifyCompletion where TStateMachine : notnull, IAsyncStateMachine;

	void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : notnull, ICriticalNotifyCompletion where TStateMachine : notnull, IAsyncStateMachine;
}
