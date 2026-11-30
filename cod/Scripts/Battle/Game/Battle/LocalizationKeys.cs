using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.DeathDialog;
using Game.Global.Localization;
using UnityEngine;

namespace Game.Battle
{
	public class LocalizationKeys : ScriptableObject
	{
		[field: SerializeField]
		public TaxKeys TaxKeys { get; private set; }

		[field: SerializeField]
		public GlobalNotificationKeys GlobalNotificationKeys { get; private set; }

		[field: SerializeField]
		public NotificationKeys NotificationKeys { get; private set; }

		[field: SerializeField]
		public InventoryHeaderKeys InventoryHeaderKeys { get; private set; }

		[field: SerializeField]
		public InventoryKeys InventoryKeys { get; private set; }

		[field: SerializeField]
		public SurrenderKeys SurrenderKeys { get; private set; }

		[field: SerializeField]
		public NotificationError NotificationError { get; private set; }

		[field: SerializeField]
		public UsableItemNotificationKeys UsableItemNotificationKeys { get; private set; }

		[field: SerializeField]
		public LocationNotificationKeys LocationNotificationKeys { get; private set; }

		[field: SerializeField]
		public CollectionKeys CollectionLocalization { get; private set; }

		[field: SerializeField]
		public CurrencyExchangeKeys CurrencyExchangeKeys { get; private set; }

		[field: Header("Localizations assets")]
		[field: SerializeField]
		public TargetActionsLocalization TargetActions { get; private set; }

		[field: SerializeField]
		public HudLocalization HudLocalization { get; private set; }

		[field: SerializeField]
		public PopupNotificationKeys PopupNotificationKeys { get; private set; }

		[field: SerializeField]
		public PartyLocalization PartyLocalization { get; private set; }

		[field: SerializeField]
		public SuicideLocalization SuicideLocalization { get; private set; }

		[field: SerializeField]
		public ExchangeMoneyLocalization ExchangeMoneyLocalization { get; private set; }

		[field: SerializeField]
		public InterruptActionsLocalization InterruptActionsLocalization { get; private set; }

		[field: SerializeField]
		public BuyCargoLocalization BuyCargoLocalization { get; private set; }

		[field: SerializeField]
		public RaidLocalization RaidLocalization { get; private set; }

		[field: SerializeField]
		public DeathScreenLocalizations DeathScreenLocalizations { get; private set; }

		[field: SerializeField]
		public BuyerLocalizationKeys BuyerLocalizations { get; private set; }

		[field: SerializeField]
		public TalkLocalizationKeys TalkLocalizations { get; private set; }

		[field: SerializeField]
		public BribeLocalization BribeLocalization { get; private set; }
	}
}
