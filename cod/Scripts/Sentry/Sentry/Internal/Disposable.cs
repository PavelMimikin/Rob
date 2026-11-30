using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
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
}
