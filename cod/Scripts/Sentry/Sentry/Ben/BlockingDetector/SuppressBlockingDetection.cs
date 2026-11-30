using System;
using System.Runtime.CompilerServices;

namespace Sentry.Ben.BlockingDetector
{
	public class SuppressBlockingDetection : IDisposable
	{
		[Nullable(1)]
		internal readonly ITaskBlockingListenerState _listener;

		[Nullable(2)]
		internal readonly DetectBlockingSynchronizationContext _context;

		public SuppressBlockingDetection()
		{
		}

		[NullableContext(1)]
		internal SuppressBlockingDetection([Nullable(2)] DetectBlockingSynchronizationContext context, ITaskBlockingListenerState listener)
		{
		}

		public void Dispose()
		{
		}
	}
}
