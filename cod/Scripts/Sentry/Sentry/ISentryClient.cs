using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Protocol.Envelopes;

namespace Sentry
{
	[NullableContext(1)]
	public interface ISentryClient
	{
		bool IsEnabled { get; }

		bool CaptureEnvelope(Envelope envelope);

		[NullableContext(2)]
		SentryId CaptureEvent([Nullable(1)] SentryEvent evt, Scope scope = null, SentryHint hint = null);

		[NullableContext(2)]
		SentryId CaptureFeedback([Nullable(1)] SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null);

		[EditorBrowsable(EditorBrowsableState.Never)]
		void CaptureTransaction(SentryTransaction transaction);

		[NullableContext(2)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void CaptureTransaction([Nullable(1)] SentryTransaction transaction, Scope scope, SentryHint hint);

		void CaptureSession(SessionUpdate sessionUpdate);

		SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, [Nullable(2)] Scope scope = null, [Nullable(new byte[] { 2, 1 })] Action<SentryMonitorOptions> configureMonitorOptions = null);

		Task FlushAsync(TimeSpan timeout);
	}
}
