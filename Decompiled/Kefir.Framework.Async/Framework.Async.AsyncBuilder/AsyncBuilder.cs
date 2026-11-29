using System;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Async.StateMachineRunner;

namespace Framework.Async.AsyncBuilder;

public class AsyncBuilder<T> : IAsyncBuilder<IAwaiter<T>, T> where T : notnull
{
	private IStateMachineRunner? _runner;

	private readonly Awaiter<T> _awaiter;

	public IAwaiter<T> Task => null;

	public static AsyncBuilder<T> Create()
	{
		return null;
	}

	public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : notnull, IAsyncStateMachine
	{
	}

	public void SetStateMachine(IAsyncStateMachine stateMachine)
	{
	}

	public void SetException(Exception exception)
	{
	}

	public void SetResult(T result)
	{
	}

	private void Clear()
	{
	}

	public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : notnull, INotifyCompletion where TStateMachine : notnull, IAsyncStateMachine
	{
	}

	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : notnull, ICriticalNotifyCompletion where TStateMachine : notnull, IAsyncStateMachine
	{
	}
}
