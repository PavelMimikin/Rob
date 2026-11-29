using System;

namespace Content.Disposable;

public class DisposableBehaviorContent<T> : IDisposableContent<T>, IDisposable
{
	private readonly IDisposeBehavior<T> _behavior;

	public T Value { get; }

	public DisposableBehaviorContent(T value, IDisposeBehavior<T> behavior)
	{
	}

	public void Dispose()
	{
	}
}
