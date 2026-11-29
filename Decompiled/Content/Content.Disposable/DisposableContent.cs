using System;

namespace Content.Disposable;

public class DisposableContent<T> : IDisposableContent<T>, IDisposable
{
	private readonly Action _disposeAction;

	public T Value { get; }

	public DisposableContent(T value, Action disposeAction)
	{
	}

	public void Dispose()
	{
	}
}
