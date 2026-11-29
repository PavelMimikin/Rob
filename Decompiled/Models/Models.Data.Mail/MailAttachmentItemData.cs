using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Data.Mail;

public class MailAttachmentItemData : CompositeData
{
	public IPrimitiveData<InventoryItemDescription> Item { get; }

	public IPrimitiveData<int> Amount { get; }

	public IPrimitiveData<int> ClaimedAmount { get; }
}
