using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Internal;
using Sentry.Protocol.Envelopes;

namespace Sentry;

public class SentryClient : ISentryClient, IDisposable
{
	private readonly SentryOptions _options;

	private readonly BackpressureMonitor? _backpressureMonitor;

	private readonly ISessionManager _sessionManager;

	private readonly RandomValuesFactory _randomValuesFactory;

	private readonly Enricher _enricher;

	internal IBackgroundWorker Worker { get; }

	internal SentryOptions Options => null;

	public bool IsEnabled => false;

	public SentryClient(SentryOptions options)
	{
	}

	internal SentryClient(SentryOptions options, IBackgroundWorker? worker = null, RandomValuesFactory? randomValuesFactory = null, ISessionManager? sessionManager = null, BackpressureMonitor? backpressureMonitor = null)
	{
	}

	public SentryId CaptureEvent(SentryEvent? @event, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope? scope = null, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	private SentryTransaction BeforeSendTransaction(SentryTransaction transaction, SentryHint hint)
	{
		return null;
	}

	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, Scope? scope = null, Action<SentryMonitorOptions>? configureMonitorOptions = null)
	{
		return default;
	}

	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	private SentryId DoSendEvent(SentryEvent @event, SentryHint? hint, Scope? scope)
	{
		return default;
	}

	private IReadOnlyCollection<Exception?>? ApplyExceptionFilters(Exception? exception)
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
