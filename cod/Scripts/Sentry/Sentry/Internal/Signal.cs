using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class Signal : IDisposable
	{
		private readonly object _lock;

		private readonly SemaphoreSlim _semaphore;

		public Signal(bool isReleasedInitially = false)
		{
		}

		public void Release()
		{
		}

		public Task WaitAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
