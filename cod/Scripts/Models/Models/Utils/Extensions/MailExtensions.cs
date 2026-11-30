using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.Models.BattleCharacter;
using Models.Models.Coins;
using Models.Models.Mail;
using Models.Models.OwnedItemsModel;
using Models.References.Mail;

namespace Models.Utils.Extensions
{
	public static class MailExtensions
	{
		public static bool CanBeClaimed(MailModel mailModel, MailAttachmentOwnedSkins ownedSkins)
		{
			return false;
		}

		public static bool HasUnreadOrUnclaimedMail(MailboxModel mailboxModel, MailAttachmentOwnedSkins ownedSkins)
		{
			return false;
		}

		public static bool CanClaimCoins(MailModel mailModel)
		{
			return false;
		}

		public static bool CanClaimCryptoCoins(MailModel mailModel)
		{
			return false;
		}

		public static bool IsCoinsBlockedByBankAccount(MailModel mailModel, bool hasBankAccount)
		{
			return false;
		}

		public static bool CanClaimSkins(MailModel mailModel, MailAttachmentOwnedSkins ownedSkins)
		{
			return false;
		}

		private static bool HasUnclaimedSkin<T>(MailAttachmentSkinsModel<T> skins, IOwnedItemsModel<T> ownedSkins)
		{
			return false;
		}

		public static bool CanClaimCash(MailModel mailModel)
		{
			return false;
		}

		public static bool CanClaimItems(MailModel mailModel)
		{
			return false;
		}

		public static void ClaimCryptoCoins(CoinsModel cryptoCoinsModel, MailModel mailModel)
		{
		}

		public static void ClaimCoins(CoinsModel coinsModel, MailModel mailModel)
		{
		}

		public static List<IEnumItem> ClaimSkins(MailAttachmentOwnedSkins ownedSkins, MailModel mailModel)
		{
			return null;
		}

		private static void ClaimSkins<T>(IEnumerable<T> mailSkins, IOwnedItemsModel<T> ownedSkins, List<IEnumItem> grantedSkins) where T : IEnumItem
		{
		}

		public static bool HasUnclaimedRealmMail(MailboxModel mailboxModel, MailAttachmentOwnedSkins ownedSkins)
		{
			return false;
		}

		public static bool HasInventoryItemAttachments(MailModel mailModel)
		{
			return false;
		}

		public static bool IsClaimAttachmentsAvailable(BattleCharacterModel battleCharacterModel)
		{
			return false;
		}

		public static bool HasExpirationTime(MailDescription mailDescription)
		{
			return false;
		}

		public static long GetExpirationTs(MailModel mailModel)
		{
			return 0L;
		}

		public static bool IsExpired(MailModel mailModel, long now)
		{
			return false;
		}
	}
}
