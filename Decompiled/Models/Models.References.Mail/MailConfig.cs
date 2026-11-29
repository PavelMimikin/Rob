using References.Attributes;

namespace Models.References.Mail;

[BinarySerializable]
public class MailConfig
{
	public int MaxMailsCount { get; }

	public int MaxAttachmentBodiesCount { get; }

	public int MaxAttachmentFBodiesCount { get; }

	public int MaxAttachmentBagsCount { get; }

	public int MaxAttachmentMasksCount { get; }

	public int MaxAttachmentKeychainsCount { get; }

	public int MaxAttachmentCarsCount { get; }

	public int MaxAttachmentHelicoptersCount { get; }

	public int MaxAttachmentWeaponSkinsCount { get; }

	public int MaxAttachmentItemsCount { get; }

	public MailConfig(int maxMailsCount, int maxAttachmentBodiesCount, int maxAttachmentFBodiesCount, int maxAttachmentBagsCount, int maxAttachmentMasksCount, int maxAttachmentKeychainsCount, int maxAttachmentCarsCount, int maxAttachmentHelicoptersCount, int maxAttachmentWeaponSkinsCount, int maxAttachmentItemsCount)
	{
	}
}
