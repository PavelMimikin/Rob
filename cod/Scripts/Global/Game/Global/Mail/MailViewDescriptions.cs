using ColorTheme;
using Core;
using Models.References.Mail;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Mail
{
	public class MailViewDescriptions : ViewDescriptions<MailDescription, MailViewDescription>
	{
		[field: SerializeField]
		[field: TimestampToDateTime]
		public long ExpiringSoonThresholdMs { get; private set; }

		[field: SerializeField]
		public int MaxItemsToShowFully { get; private set; }

		[field: SerializeField]
		public Sprite CashItemSprite { get; private set; }

		[field: SerializeField]
		public Sprite CoinsItemSprite { get; private set; }

		[field: SerializeField]
		public Sprite CryptoItemSprite { get; private set; }

		[field: SerializeField]
		public PaletteColor CashItemColor { get; private set; }

		[field: SerializeField]
		public PaletteColor CoinsItemColor { get; private set; }

		[field: SerializeField]
		public PaletteColor ItemColor { get; private set; }

		[field: SerializeField]
		public MailCurrencyTooltipDescription CoinsTooltip { get; private set; }

		[field: SerializeField]
		public MailCurrencyTooltipDescription CryptoTooltip { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString>.ReadOnly SkinTooltipName { get; private set; }

		[field: SerializeField]
		public LocalizedString SkinTooltipDescription { get; private set; }

		[field: SerializeField]
		public Text RemoveMailDialogTitle { get; private set; }

		[field: SerializeField]
		public Text RemoveMailDialogDescription { get; private set; }

		[field: SerializeField]
		public Text NeedToBeAtHomeOrBarNotification { get; private set; }

		[field: SerializeField]
		public Text NotEnoughInventorySpaceNotification { get; private set; }

		[field: SerializeField]
		public Text NeedToBeAtHomeOrBarError { get; private set; }

		[field: SerializeField]
		public Text NotEnoughInventorySpaceError { get; private set; }

		[field: SerializeField]
		public Text NeedBankAccountNotification { get; private set; }

		[field: SerializeField]
		public Text NeedBankAccountError { get; private set; }

		[field: SerializeField]
		public Text ConfirmRemove { get; private set; }

		[field: SerializeField]
		public Text CancelRemove { get; private set; }
	}
}
