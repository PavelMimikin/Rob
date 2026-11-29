using System;
using System.Diagnostics;
using System.Threading;
using Sentry.Threading;

namespace Sentry.Internal;

[DebuggerDisplay("Name = {Name}, Capacity = {Capacity}, Additions = {_additions}, AddCount = {AddCount}, IsDisposed = {_disposed}")]
internal sealed class BatchBuffer<TItem> : IDisposable where TItem : notnull
{
	internal ref struct FlushScope : IDisposable
	{
		private BatchBuffer<TItem>? _lockObj = null;

		private ScopedCountdownLock.LockScope _scope = default;

		internal bool IsEntered => false;

		internal FlushScope(BatchBuffer<TItem> lockObj, ScopedCountdownLock.LockScope scope)
		{
		}

		internal TItem[] Flush()
		{
			return null;
		}

		public void Dispose()
		{
		}
	}

	private readonly TItem[] _array;

	private int _additions;

	private readonly ScopedCountdownLock _addLock;

	private readonly Timer _timer;

	private readonly TimeSpan _timeout;

	private readonly Action<BatchBuffer<TItem>> _timeoutExceededAction;

	private bool _disposed;

	internal string Name { get; }

	internal int Capacity => 0;

	internal bool IsEmpty => false;

	private int AddCount => 0;

	public BatchBuffer(int capacity, TimeSpan timeout, Action<BatchBuffer<TItem>> timeoutExceededAction, string? name = null)
	{
	}

	internal BatchBufferAddStatus Add(TItem item)
	{
		return BatchBufferAddStatus.AddedFirst;
	}

	internal FlushScope TryEnterFlushScope()
	{
		return default;
	}

	private void ExitFlushScope()
	{
	}

	internal void OnIntervalElapsed(object? state)
	{
	}

	private TItem[] ToArrayAndClear()
	{
		return null;
	}

	private TItem[] ToArrayAndClear(int length)
	{
		return null;
	}

	private TItem[] ToArray(int length)
	{
		return null;
	}

	private void Clear(int length)
	{
	}

	private void EnableTimer()
	{
	}

	private void DisableTimer()
	{
	}

	public void Dispose()
	{
	}

	private static void ThrowIfLessThanTwo(int value, string paramName)
	{
	}

	private static void ThrowIfNegativeOrZero(TimeSpan value, string paramName)
	{
	}
}
