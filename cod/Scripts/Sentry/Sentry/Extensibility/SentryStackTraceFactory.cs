using System;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	public sealed class SentryStackTraceFactory : ISentryStackTraceFactory
	{
		[Nullable(1)]
		private readonly SentryOptions _options;

		[NullableContext(1)]
		public SentryStackTraceFactory(SentryOptions options)
		{
		}

		[NullableContext(2)]
		public SentryStackTrace Create(Exception exception = null)
		{
			return null;
		}
	}
}
