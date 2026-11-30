using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class ScopeObserver : IScopeObserver
	{
		private readonly SentryOptions _options;

		private readonly string _name;

		public ScopeObserver(string name, SentryOptions options)
		{
		}

		public void AddBreadcrumb(Breadcrumb breadcrumb)
		{
		}

		public abstract void AddBreadcrumbImpl(Breadcrumb breadcrumb);

		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public abstract void SetExtraImpl(string key, [Nullable(2)] string value);

		public void SetTag(string key, string value)
		{
		}

		public abstract void SetTagImpl(string key, string value);

		public void UnsetTag(string key)
		{
		}

		public abstract void UnsetTagImpl(string key);

		[NullableContext(2)]
		public void SetUser(SentryUser user)
		{
		}

		public abstract void SetUserImpl(SentryUser user);

		public abstract void UnsetUserImpl();

		public void SetTrace(SentryId traceId, SpanId parentSpanId)
		{
		}

		public abstract void SetTraceImpl(SentryId traceId, SpanId parentSpanId);

		public void AddAttachment(SentryAttachment attachment)
		{
		}

		public abstract void AddAttachmentImpl(SentryAttachment attachment);

		public void ClearAttachments()
		{
		}

		public abstract void ClearAttachmentsImpl();
	}
}
