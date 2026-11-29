using System;
using System.Diagnostics;
using System.Threading;
using Sentry.Internal;

namespace Sentry.Threading;

[DebuggerDisplay("IsSet = {IsSet}, Count = {Count}, IsEngaged = {IsEngaged}")]
internal sealed class ScopedCountdownLock : IDisposable
{
	internal ref struct CounterScope : IDisposable
	{
		private ScopedCountdownLock? _lockObj = null;

		internal bool IsEntered => false;

		internal CounterScope(ScopedCountdownLock lockObj)
		{
		}

		public void Dispose()
		{
		}
	}

	internal ref struct LockScope : IDisposable
	{
		private ScopedCountdownLock? _lockObj = null;

		internal bool IsEntered => false;

		internal LockScope(ScopedCountdownLock lockObj)
		{
		}

		internal void Wait()
		{
		}

		public void Dispose()
		{
		}
	}

	private readonly CountdownEvent _event;

	private InterlockedBoolean _isEngaged;

	internal bool IsSet => false;

	internal int Count => 0;

	internal bool IsEngaged => false;

	internal ScopedCountdownLock()
	{
	}

	internal CounterScope TryEnterCounterScope()
	{
		return default;
	}

	private void ExitCounterScope()
	{
	}

	internal LockScope TryEnterLockScope()
	{
		return default;
	}

	private void ExitLockScope()
	{
	}

	public void Dispose()
	{
	}
}
