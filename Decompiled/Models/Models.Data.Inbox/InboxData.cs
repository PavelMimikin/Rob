using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Mail;
using Models.References.Mail;
using Models.References.Transaction;

namespace Models.Data.Inbox;

public class InboxData : CompositeData
{
	public IPrimitiveData<TransactionDescription> Transaction { get; }

	public IPrimitiveData<MailDescription> Mail { get; }

	public MailAttachmentsData MailAttachments { get; }
}
