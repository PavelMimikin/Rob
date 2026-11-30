using System.Runtime.CompilerServices;
using Models.Data.Mail;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Mail;
using Models.References.Weapon;

namespace Models.Models.Mail
{
	public class MailModel
	{
		private readonly MailData _data;

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<CharacterBodyDescription> _003CBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<CharacterFBodyDescription> _003CFBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<CharacterBagDescription> _003CBags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<CharacterMaskDescription> _003CMasks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<CharacterKeychainDescription> _003CKeychains_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<CarDescription> _003CCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<HelicopterDescription> _003CHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentSkinsModel<WeaponSkinDescription> _003CWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailAttachmentItemsModel _003CItems_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public MailDescription Description
		{
			get
			{
				return null;
			}
		}

		public long ReceivedTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsRead
		{
			get
			{
				return false;
			}
		}

		public bool IsCoinsClaimed
		{
			get
			{
				return false;
			}
		}

		public bool IsCryptoCoinsClaimed
		{
			get
			{
				return false;
			}
		}

		public int CryptoCoinsAmount
		{
			get
			{
				return 0;
			}
		}

		public int CoinsAmount
		{
			get
			{
				return 0;
			}
		}

		public int CashAmount
		{
			get
			{
				return 0;
			}
		}

		public int ClaimedCashAmount
		{
			get
			{
				return 0;
			}
		}

		public MailAttachmentSkinsModel<CharacterBodyDescription> Bodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBodies_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<CharacterFBodyDescription> FBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodies_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<CharacterBagDescription> Bags
		{
			[CompilerGenerated]
			get
			{
				return _003CBags_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<CharacterMaskDescription> Masks
		{
			[CompilerGenerated]
			get
			{
				return _003CMasks_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<CharacterKeychainDescription> Keychains
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychains_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<CarDescription> Cars
		{
			[CompilerGenerated]
			get
			{
				return _003CCars_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<HelicopterDescription> Helicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopters_003Ek__BackingField;
			}
		}

		public MailAttachmentSkinsModel<WeaponSkinDescription> WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public MailAttachmentItemsModel Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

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
}
