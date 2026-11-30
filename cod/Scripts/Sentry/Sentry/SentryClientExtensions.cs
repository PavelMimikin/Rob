using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class SentryClientExtensions
	{
		[Nullable(2)]
		[field: Nullable(2)]
		internal static SentryOptions SentryOptionsForTestingOnly
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public static SentryId CaptureException(this ISentryClient client, Exception ex)
		{
			return default(SentryId);
		}

		public static SentryId CaptureMessage(this ISentryClient client, string message, SentryLevel level = SentryLevel.Info)
		{
			return default(SentryId);
		}

		[NullableContext(2)]
		public static SentryId CaptureFeedback([Nullable(1)] this ISentryClient client, [Nullable(1)] string message, string contactEmail = null, string name = null, string replayId = null, string url = null, SentryId? associatedEventId = null, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		public static SentryId CaptureFeedback(this ISentryClient client, SentryFeedback feedback, [Nullable(2)] Scope scope = null, [Nullable(2)] SentryHint hint = null)
		{
			return default(SentryId);
		}

		public static void Flush(this ISentryClient client)
		{
		}

		public static void Flush(this ISentryClient client, TimeSpan timeout)
		{
		}

		public static Task FlushAsync(this ISentryClient client)
		{
			return null;
		}

		internal static SentryOptions GetSentryOptions(this ISentryClient clientOrHub)
		{
			return null;
		}

		[Obsolete("WARNING: This method is meant for internal usage only")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static SentryOptions GetInternalSentryOptions(this ISentryClient clientOrHub)
		{
			return null;
		}
	}
}
