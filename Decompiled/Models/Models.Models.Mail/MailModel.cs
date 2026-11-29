using Models.Data.Mail;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Mail;
using Models.References.Weapon;

namespace Models.Models.Mail;

public class MailModel
{
	private readonly MailData _data;

	public int Id { get; }

	public MailDescription Description => null;

	public long ReceivedTs => 0L;

	public bool IsRead => false;

	public bool IsCoinsClaimed => false;

	public bool IsCryptoCoinsClaimed => false;

	public int CryptoCoinsAmount => 0;

	public int CoinsAmount => 0;

	public int CashAmount => 0;

	public int ClaimedCashAmount => 0;

	public MailAttachmentSkinsModel<CharacterBodyDescription> Bodies { get; }

	public MailAttachmentSkinsModel<CharacterFBodyDescription> FBodies { get; }

	public MailAttachmentSkinsModel<CharacterBagDescription> Bags { get; }

	public MailAttachmentSkinsModel<CharacterMaskDescription> Masks { get; }

	public MailAttachmentSkinsModel<CharacterKeychainDescription> Keychains { get; }

	public MailAttachmentSkinsModel<CarDescription> Cars { get; }

	public MailAttachmentSkinsModel<HelicopterDescription> Helicopters { get; }

	public MailAttachmentSkinsModel<WeaponSkinDescription> WeaponSkins { get; }

	public MailAttachmentItemsModel Items { get; }

	public MailModel(int id, MailData data)
	{
	}

	public void Set(MailDescription description, long receivedTs, MailAttachments attachments)
	{
	}

	public void MarkRead()
	{
	}

	public void MarkCoinsClaimed()
	{
	}

	public void MarkCryptoCoinsClaimed()
	{
	}

	public void ClaimCash(int amount)
	{
	}
}
