using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Sentry.Threading;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("Name = {Name}, Capacity = {Capacity}, Additions = {_additions}, AddCount = {AddCount}, IsDisposed = {_disposed}")]
	internal sealed class BatchBuffer<TItem> : IDisposable
	{
		[NullableContext(0)]
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		[CompilerFeatureRequired("RefStructs")]
		internal struct FlushScope : IDisposable
		{
			[Nullable(new byte[] { 2, 1 })]
			private BatchBuffer<TItem> _lockObj;

			private ScopedCountdownLock.LockScope _scope;

			internal bool IsEntered
			{
				get
				{
					return false;
				}
			}

			[NullableContext(1)]
			internal FlushScope(BatchBuffer<TItem> lockObj, ScopedCountdownLock.LockScope scope)
			{
				_lockObj = null;
				_scope = default(ScopedCountdownLock.LockScope);
			}

			[NullableContext(1)]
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

		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		internal string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		internal int Capacity
		{
			get
			{
				return 0;
			}
		}

		internal bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		private int AddCount
		{
			get
			{
				return 0;
			}
		}

		public BatchBuffer(int capacity, TimeSpan timeout, Action<BatchBuffer<TItem>> timeoutExceededAction, [Nullable(2)] string name = null)
		{
		}

		internal BatchBufferAddStatus Add(TItem item)
		{
			return BatchBufferAddStatus.AddedFirst;
		}

		[NullableContext(0)]
		internal FlushScope TryEnterFlushScope()
		{
			return default(FlushScope);
		}

		private void ExitFlushScope()
		{
		}

		[NullableContext(2)]
		internal void OnIntervalElapsed(object state)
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
}
