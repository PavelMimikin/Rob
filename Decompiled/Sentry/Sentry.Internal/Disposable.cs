using System;

namespace Sentry.Internal;

internal class Disposable : IDisposable
{
	private readonly Action _dispose;

	public Disposable(Action dispose)
	{
	}

	public void Dispose()
	{
	}

	public static IDisposable Create(Action dispose)
	{
		return null;
	}
}
