using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity.Native
{
	[NullableContext(1)]
	[Nullable(0)]
	public class NativeScopeObserver : ScopeObserver
	{
		public NativeScopeObserver(SentryOptions options)
			: base(null, null)
		{
		}

		public override void AddBreadcrumbImpl(Breadcrumb breadcrumb)
		{
		}

		public override void SetExtraImpl(string key, [Nullable(2)] string value)
		{
		}

		public override void SetTagImpl(string key, string value)
		{
		}

		public override void UnsetTagImpl(string key)
		{
		}

		public override void SetUserImpl(SentryUser user)
		{
		}

		public override void UnsetUserImpl()
		{
		}

		public override void SetTraceImpl(SentryId traceId, SpanId spanId)
		{
		}

		public override void AddFileAttachmentImpl(string filePath, string fileName, [Nullable(2)] string contentType)
		{
		}

		public override void AddByteAttachmentImpl(byte[] data, string fileName, [Nullable(2)] string contentType)
		{
		}

		public override void ClearAttachmentsImpl()
		{
		}

		private static string GetTimestamp(DateTimeOffset timestamp)
		{
			return null;
		}
	}
}
