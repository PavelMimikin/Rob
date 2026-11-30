using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("{FileName}")]
	public class SentryAttachment
	{
		[CompilerGenerated]
		private readonly AttachmentType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IAttachmentContent _003CContent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CFileName_003Ek__BackingField;

		[Nullable(2)]
		[CompilerGenerated]
		private readonly string _003CContentType_003Ek__BackingField;

		public AttachmentType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public IAttachmentContent Content
		{
			[CompilerGenerated]
			get
			{
				return _003CContent_003Ek__BackingField;
			}
		}

		public string FileName
		{
			[CompilerGenerated]
			get
			{
				return _003CFileName_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public string ContentType
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CContentType_003Ek__BackingField;
			}
		}

		public SentryAttachment(AttachmentType type, IAttachmentContent content, string fileName, [Nullable(2)] string contentType)
		{
		}
	}
}
