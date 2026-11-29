using System.Collections.Generic;
using Framework.Replication.Data.List;
using Models.Data.Mail;
using Models.References.Inventory;

namespace Models.Models.Mail;

public class MailAttachmentItemsModel
{
	private readonly IListData<MailAttachmentItemData> _data;

	public int Count => 0;

	public MailAttachmentItemsModel(IListData<MailAttachmentItemData> data)
	{
	}

	public InventoryItemDescription GetItem(int index)
	{
		return null;
	}

	public int GetAmount(int index)
	{
		return 0;
	}

	public int GetClaimedAmount(int index)
	{
		return 0;
	}

	public bool IsClaimed(int index)
	{
		return false;
	}

	public void Set(List<(InventoryItemDescription Item, int Amount)> items)
	{
	}

	public void Claim(int index, int amount)
	{
	}
}
