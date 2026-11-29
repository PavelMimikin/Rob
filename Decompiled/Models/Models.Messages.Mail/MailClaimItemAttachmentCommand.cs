using Models.References;

namespace Models.Messages.Mail;

public readonly struct MailClaimItemAttachmentCommand
{
	public bool IsCash { get; } = false;

	public int ItemIndex { get; } = 0;

	public InventoryTakeCommandTypeDescription Type { get; } = null;

	public int SlotIndex { get; } = 0;

	public int Count { get; } = 0;

	public MailClaimItemAttachmentCommand(bool isCash, int itemIndex, InventoryTakeCommandTypeDescription type, int slotIndex, int count)
	{
	}
}
