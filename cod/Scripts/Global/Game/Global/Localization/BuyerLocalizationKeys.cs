using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	public class BuyerLocalizationKeys : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString MiniTooltipHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString MiniTooltipDescription { get; private set; }

		[field: SerializeField]
		public Text<int> TooltipLevel { get; private set; }

		[field: SerializeField]
		public Text<int> TooltipPercent { get; private set; }

		[field: SerializeField]
		public LocalizedString TooltipDescription { get; private set; }
	}
}
