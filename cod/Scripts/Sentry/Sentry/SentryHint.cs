using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryHint
	{
		[Nullable(2)]
		private readonly SentryOptions _options;

		private readonly List<SentryAttachment> _attachments;

		[Nullable(new byte[] { 2, 1, 2 })]
		private Dictionary<string, object> _items;

		public ICollection<SentryAttachment> Attachments
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IDictionary<string, object> Items
		{
			get
			{
				return null;
			}
		}

		public SentryHint()
		{
		}

		[NullableContext(2)]
		internal SentryHint(SentryOptions options)
		{
		}

		public SentryHint(string key, [Nullable(2)] object value)
		{
		}

		internal void AddAttachmentsFromScope(Scope scope)
		{
		}

		public void AddAttachment(string filePath, AttachmentType type = AttachmentType.Default, [Nullable(2)] string contentType = null)
		{
		}

		public void AddAttachment(byte[] data, string fileName, AttachmentType type = AttachmentType.Default, [Nullable(2)] string contentType = null)
		{
		}

		public static SentryHint WithAttachments(params SentryAttachment[] attachments)
		{
			return null;
		}

		public static SentryHint WithAttachments(IEnumerable<SentryAttachment> attachments)
		{
			return null;
		}
	}
}
