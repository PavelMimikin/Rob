using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Payments
{
	[CreateAssetMenu(fileName = "PaymentsLocalization", menuName = "ScriptableObjects/Localizations/PaymentsLocalization")]
	public class PaymentsLocalization : ScriptableObject
	{
		[field: Header("Purchase Delivered")]
		[field: SerializeField]
		public LocalizedString PurchaseCompletedTitle { get; private set; }

		[field: SerializeField]
		public Text CryptoCoinsPurchasedDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString PurchaseDeliveredAccept { get; private set; }

		[field: Header("Processing Dialog")]
		[field: SerializeField]
		public Text ProcessingDescription { get; private set; }
	}
}
