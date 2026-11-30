using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IScopeObserver
	{
		void AddBreadcrumb(Breadcrumb breadcrumb);

		void SetExtra(string key, [Nullable(2)] object value);

		void SetTag(string key, string value);

		void UnsetTag(string key);

		[NullableContext(2)]
		void SetUser(SentryUser user);

		void SetTrace(SentryId traceId, SpanId parentSpanId);

		void AddAttachment(SentryAttachment attachment);

		void ClearAttachments();
	}
}
