using System.Runtime.CompilerServices;
using Core;
using Models.References;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Offers;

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
	public Vector2 PurchaseDeliveredIconSizeDelta
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector2 PurchaseDeliveredIconPivot
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector2 PurchaseDeliveredIconAnchoredPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
