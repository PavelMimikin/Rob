using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Sentry.Internal;

namespace Sentry.Threading
{
	[DebuggerDisplay("IsSet = {IsSet}, Count = {Count}, IsEngaged = {IsEngaged}")]
	internal sealed class ScopedCountdownLock : IDisposable
	{
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		[CompilerFeatureRequired("RefStructs")]
		internal struct CounterScope : IDisposable
		{
			[Nullable(2)]
			private ScopedCountdownLock _lockObj;

			internal bool IsEntered
			{
				get
				{
					return false;
				}
			}

			[NullableContext(1)]
			internal CounterScope(ScopedCountdownLock lockObj)
			{
				_lockObj = null;
			}

			public void Dispose()
			{
			}
		}

		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		[CompilerFeatureRequired("RefStructs")]
		internal struct LockScope : IDisposable
		{
			[Nullable(2)]
			private ScopedCountdownLock _lockObj;

			internal bool IsEntered
			{
				get
				{
					return false;
				}
			}

			[NullableContext(1)]
			internal LockScope(ScopedCountdownLock lockObj)
			{
				_lockObj = null;
			}

			internal void Wait()
			{
			}

			public void Dispose()
			{
			}
		}

		[Nullable(1)]
		private readonly CountdownEvent _event;

		private InterlockedBoolean _isEngaged;

		internal bool IsSet
		{
			get
			{
				return false;
			}
		}

		internal int Count
		{
			get
			{
				return 0;
			}
		}

		internal bool IsEngaged
		{
			get
			{
				return false;
			}
		}

		internal ScopedCountdownLock()
		{
		}

		internal CounterScope TryEnterCounterScope()
		{
			return default(CounterScope);
		}

		private void ExitCounterScope()
		{
		}

		internal LockScope TryEnterLockScope()
		{
			return default(LockScope);
		}

		private void ExitLockScope()
		{
		}

		public void Dispose()
		{
		}
	}
}
