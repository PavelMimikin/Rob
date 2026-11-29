using Framework.Async.StateMachineRunner;

namespace System.Runtime.CompilerServices;

public struct AsyncVoidMethodBuilder
{
	private IStateMachineRunner? _runner;

	public static AsyncVoidMethodBuilder Create()
	{
		return default;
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

	public void SetResult()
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
