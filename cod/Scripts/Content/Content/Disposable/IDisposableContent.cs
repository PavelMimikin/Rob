using System;

namespace Content.Disposable
{
	public interface IDisposableContent<out T> : IDisposable
	{
		T Value { get; }
	}
}
