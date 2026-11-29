using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace Framework.Async.Awaiter;

public class Awaiter<T> : IAwaiter<T>, INotifyCompletion, IDeferred<T> where T : notnull
{
	private Action? _continuation;

	private bool _isCompleted;

	private T? _result;

	private ExceptionDispatchInfo? _exceptionInfo;

	public bool IsCompleted => false;

	public void OnCompleted(Action continuation)
	{
	}

	public T GetResult()
	{
		return default;
	}

	public IAwaiter<T> GetAwaiter()
	{
		return null;
	}

	public void ThrowException(Exception exception)
	{
	}

	public void Complete(T result)
	{
	}

	private void Continue()
	{
	}
}
