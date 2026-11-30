using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Internal;
using Sentry.Protocol.Envelopes;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryClient : ISentryClient, IDisposable
	{
		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly BackpressureMonitor _backpressureMonitor;

		private readonly ISessionManager _sessionManager;

		private readonly RandomValuesFactory _randomValuesFactory;

		private readonly Enricher _enricher;

		[CompilerGenerated]
		private readonly IBackgroundWorker _003CWorker_003Ek__BackingField;

		internal IBackgroundWorker Worker
		{
			[CompilerGenerated]
			get
			{
				return _003CWorker_003Ek__BackingField;
			}
		}

		internal SentryOptions Options
		{
			get
			{
				return null;
			}
		}

		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		public SentryClient(SentryOptions options)
		{
		}

		[NullableContext(2)]
		internal SentryClient([Nullable(1)] SentryOptions options, IBackgroundWorker worker = null, RandomValuesFactory randomValuesFactory = null, ISessionManager sessionManager = null, BackpressureMonitor backpressureMonitor = null)
		{
		}

		[NullableContext(2)]
		public SentryId CaptureEvent(SentryEvent @event, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		[NullableContext(2)]
		public SentryId CaptureFeedback([Nullable(1)] SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		public void CaptureTransaction(SentryTransaction transaction)
		{
		}

		[NullableContext(2)]
		public void CaptureTransaction([Nullable(1)] SentryTransaction transaction, Scope scope, SentryHint hint)
		{
		}

		private SentryTransaction BeforeSendTransaction(SentryTransaction transaction, SentryHint hint)
		{
			return null;
		}

		public void CaptureSession(SessionUpdate sessionUpdate)
		{
		}

		public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, [Nullable(2)] Scope scope = null, [Nullable(new byte[] { 2, 1 })] Action<SentryMonitorOptions> configureMonitorOptions = null)
		{
			return default(SentryId);
		}

		public Task FlushAsync(TimeSpan timeout)
		{
			return null;
		}

		[NullableContext(2)]
		private SentryId DoSendEvent([Nullable(1)] SentryEvent @event, SentryHint hint, Scope scope)
		{
			return default(SentryId);
		}

		[NullableContext(2)]
		private IReadOnlyCollection<Exception> ApplyExceptionFilters(Exception exception)
		{
			return null;
		}

		public bool CaptureEnvelope(Envelope envelope)
		{
			return false;
		}

		public void Dispose()
		{
		}
	}
}
