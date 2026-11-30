using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.Mail.Views
{
	public class MailDialogView : MonoBehaviour
	{
		public enum CurrencyContainerState
		{
			HasCurrency = 0,
			NoCurrency = 1
		}

		public enum ItemsContainerState
		{
			HasItems = 0,
			NoItems = 1
		}

		public enum ReceivedState
		{
			NotReceived = 0,
			Received = 1
		}

		public enum MailListState
		{
			Normal = 0,
			Empty = 1,
			Full = 2
		}

		public enum MailRealmState
		{
			NotInRealm = 0,
			InRealm = 1
		}

		[field: Header("Root Container")]
		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public EnumStateElement<MailListState> MailListStateValue { get; private set; }

		[field: Header("Messages Container")]
		[field: SerializeField]
		public TextLabel<int, int> MailboxCapacityCounter { get; private set; }

		[field: SerializeField]
		public ScrollRect MessagesScrollRect { get; private set; }

		[field: SerializeField]
		public Transform MessagesContainer { get; private set; }

		[field: SerializeField]
		public CompositeButtonView DeleteReadMailButton { get; private set; }

		[field: Header("Current Message Container")]
		[field: SerializeField]
		public GameObject SelectedMailContainer { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ClaimButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RemoveButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent MessageTitleText { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent MessageText { get; private set; }

		[field: SerializeField]
		public LocalizedDateView MessageDate { get; private set; }

		[field: SerializeField]
		public EnumStateElement<MailRealmState> SelectedMailRealmStateValue { get; private set; }

		[field: SerializeField]
		public EnumStateElement<CurrencyContainerState> CurrencyContainerStateValue { get; private set; }

		[field: SerializeField]
		public Transform ItemsErrorsContainer { get; private set; }

		[field: SerializeField]
		public ScrollRect CurrentMessageScrollRect { get; private set; }

		[field: Header("Currency Amount")]
		[field: SerializeField]
		public MailDialogCurrencyView CashAmountView { get; private set; }

		[field: SerializeField]
		public MailDialogCurrencyView CoinsAmountView { get; private set; }

		[field: SerializeField]
		public MailDialogCurrencyView CryptoCoinsAmountView { get; private set; }

		[field: Header("Items")]
		[field: SerializeField]
		public EnumStateElement<ItemsContainerState> ItemsContainerStateValue { get; private set; }

		[field: SerializeField]
		public Transform ItemsContainer { get; private set; }
	}
}
