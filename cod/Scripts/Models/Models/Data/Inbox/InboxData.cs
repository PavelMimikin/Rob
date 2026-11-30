using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Mail;
using Models.References.Mail;
using Models.References.Transaction;

namespace Models.Data.Inbox
{
	public class InboxData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<TransactionDescription> _003CTransaction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<MailDescription> _003CMail_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentsData _003CMailAttachments_003Ek__BackingField;

		public IPrimitiveData<TransactionDescription> Transaction
		{
			[CompilerGenerated]
			get
			{
				return _003CTransaction_003Ek__BackingField;
			}
		}

		public IPrimitiveData<MailDescription> Mail
		{
			[CompilerGenerated]
			get
			{
				return _003CMail_003Ek__BackingField;
			}
		}

		public MailAttachmentsData MailAttachments
		{
			[CompilerGenerated]
			get
			{
				return _003CMailAttachments_003Ek__BackingField;
			}
		}
	}
}
