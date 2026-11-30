using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages.Mail
{
	public class MailClaimItemAttachmentCommandData : CompositeData
	{
		private readonly IPrimitiveData<bool> _isCash;

		private readonly IPrimitiveData<int> _itemIndex;

		private readonly IPrimitiveData<InventoryTakeCommandTypeDescription> _type;

		private readonly IPrimitiveData<int> _slotIndex;

		private readonly IPrimitiveData<int> _count;

		public void Set(MailClaimItemAttachmentCommand command)
		{
		}

		public MailClaimItemAttachmentCommand Get()
		{
			return default(MailClaimItemAttachmentCommand);
		}
	}
}
