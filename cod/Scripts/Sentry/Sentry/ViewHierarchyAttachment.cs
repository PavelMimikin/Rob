using System.Runtime.CompilerServices;

namespace Sentry
{
	public class ViewHierarchyAttachment : SentryAttachment
	{
		[NullableContext(1)]
		public ViewHierarchyAttachment(IAttachmentContent content)
			: base(AttachmentType.Default, null, null, null)
		{
		}
	}
}
