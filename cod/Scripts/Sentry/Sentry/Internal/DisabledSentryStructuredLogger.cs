using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DisabledSentryStructuredLogger : SentryStructuredLogger
	{
		[CompilerGenerated]
		private static readonly DisabledSentryStructuredLogger _003CInstance_003Ek__BackingField;

		internal static DisabledSentryStructuredLogger Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		internal DisabledSentryStructuredLogger()
		{
		}

		protected override void CaptureLog(SentryLogLevel level, string template, [Nullable(new byte[] { 2, 1 })] object[] parameters, [Nullable(new byte[] { 2, 1 })] Action<SentryLog> configureLog)
		{
		}

		protected internal override void CaptureLog(SentryLog log)
		{
		}

		protected internal override void Flush()
		{
		}
	}
}
