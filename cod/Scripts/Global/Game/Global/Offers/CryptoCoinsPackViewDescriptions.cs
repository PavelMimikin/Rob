using Core;
using Models.References;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Offers
{
	public class CryptoCoinsPackViewDescriptions : ViewDescriptions<CryptoCoinsPackDescription, CryptoCoinsPackViewDescription>
	{
		[field: Header("Offer Pack")]
		[field: SerializeField]
		public LocalizedString BuyOfferPackTitle { get; private set; }

		[field: SerializeField]
		public Text<Money, Money, string>.ReadOnly BuyOfferPackDescription { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly BuyOfferPackBuy { get; private set; }

		[field: SerializeField]
		public LocalizedString BuyOfferPackCancel { get; private set; }

		[field: Header("Steam Overlay Requirement")]
		[field: SerializeField]
		public LocalizedString SteamOverlayRequirementTitle { get; private set; }

		[field: SerializeField]
		public Text SteamOverlayRequirementDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString SteamOverlayRequirementAccept { get; private set; }

		[field: Header("Purchase Delivered Icon")]
		[field: SerializeField]
		public Vector2 PurchaseDeliveredIconSizeDelta { get; private set; }

		[field: SerializeField]
		public Vector2 PurchaseDeliveredIconPivot { get; private set; }

		[field: SerializeField]
		public Vector2 PurchaseDeliveredIconAnchoredPosition { get; private set; }
	}
}
