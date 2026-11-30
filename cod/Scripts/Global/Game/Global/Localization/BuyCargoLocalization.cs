using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	[CreateAssetMenu(fileName = "BuyCargoLocalization", menuName = "ScriptableObjects/Localizations/BuyCargoLocalization")]
	public class BuyCargoLocalization : ScriptableObject
	{
		[field: Header("Modal Dialog")]
		[field: SerializeField]
		public LocalizedString Header { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public LocalizedString NoBaseWarning { get; private set; }

		[field: Header("Cargo exchanger")]
		[field: SerializeField]
		public LocalizedString CargoExchangerTooltipTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString CargoExchangerTooltipDescription { get; private set; }
	}
}
